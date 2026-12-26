#pragma once
#include <string>

// Resolve game data without changing the host process's current directory.
#ifdef PROJECTX_EMBEDDED
#include <filesystem>
inline std::string& GameplayRoot() {
    static std::string root;
    return root;
}
inline std::string GameplayPath(const std::string& relative) {
    if (relative.empty()) return {};
    return (std::filesystem::u8path(GameplayRoot()) / std::filesystem::u8path(relative)).lexically_normal().generic_u8string();
}
#else
inline std::string GameplayPath(const std::string& relative) { return relative; }
#endif
