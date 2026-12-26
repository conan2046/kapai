// In-process delivery of local gameplay events. No socket or communication thread.
#include "gyu/g_socket_server.h"
#include <deque>
#include <stdexcept>
#include <cstring>

namespace {
std::deque<std::string> updates;
}
namespace gyu { namespace net {
CSocketServer::CSocketServer() : m_epollNum(0), m_epollEvent(nullptr),
    m_isMultithread(false), m_listenSock(0), m_epollFd(0) {}
CSocketServer::~CSocketServer() = default;

void CSocketServer::SendMsg(int owner, CNetMessage &event, bool)
{
    if (owner != 1) return;
    const std::string &data = *event.GetMsgData();
    if (data.size() < 6 || data.size() > 16777220) throw std::length_error("invalid gameplay event");
    updates.emplace_back(data, 4); // two-byte event kind followed by its payload
}

void CSocketServer::ObserveConnectClose(boost::function<void(int)> callback) { m_onClose = callback; }
void CSocketServer::CloseConnect(int owner) { if (owner == 1 && m_onClose) m_onClose(owner); }
bool CSocketServer::IsServer(int) { return false; }
void CSocketServer::SendServerMsg(int, CNetMessage &, bool) {}
CNetMessage *CSocketServer::GetPackage(int &) { return nullptr; }
void CSocketServer::DestroyPackage() { updates.clear(); }
void CSocketServer::DespatchEvent(int) {}
bool CSocketServer::OnAccept(int, sockaddr_in *) { return false; }
void CSocketServer::OnRecv(int) {}
void CSocketServer::OnSend(int) {}
void CSocketServer::NolockOnSend(int) {}
} }

extern "C" __declspec(dllexport) int PX_ReadEvent(void *output, int capacity)
{
    if (updates.empty()) return 0;
    const auto &data = updates.front();
    const int size = static_cast<int>(data.size());
    if (!output || capacity < size) return -size;
    std::memcpy(output, data.data(), size);
    updates.pop_front();
    return size;
}
