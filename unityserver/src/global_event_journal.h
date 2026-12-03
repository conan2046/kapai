#pragma once

#include <cstdint>
#include <cstdlib>
#include <string>

// The caller owns the database transaction. Enqueue must use the connection
// which saves the business operation; consumer acknowledgements must use the
// transaction which saves that consumer's progress.
namespace GlobalEventJournal {
// Allows nested item callbacks to participate in the business owner's
// transaction, without opening a second SQLite writer connection.
template<class Database> class ScopedConnection {
public:
    explicit ScopedConnection(Database*& slot) : slot_(slot), previous_(slot) {}
    ~ScopedConnection() { Reset(); }
    void Enter(Database* db) { slot_ = db; active_ = true; }
    void Reset() { if (active_) { slot_ = previous_; active_ = false; } }
private:
    Database*& slot_;
    Database* previous_;
    bool active_ = false;
};
struct Entry {
    std::uint64_t id = 0;
    std::uint32_t role = 0;
    std::uint16_t type = 0;
    int value = 0;
    int parameter = 0;
    bool taskDone = false;
    bool storyDone = false;
};

inline std::string Quote(const std::string& value) {
    std::string out("'");
    for (char c : value) { out += c; if (c == '\'') out += '\''; }
    return out + "'";
}

template<class Database> bool Ensure(Database* db) {
    return db && db->Query("CREATE TABLE IF NOT EXISTS unity_global_event_journal("
        "id INTEGER PRIMARY KEY AUTOINCREMENT,role_id INTEGER NOT NULL REFERENCES role_info(id) ON DELETE CASCADE,"
        "source TEXT NOT NULL,request_id TEXT NOT NULL,ordinal INTEGER NOT NULL,"
        "type INTEGER NOT NULL,value INTEGER NOT NULL,parameter INTEGER NOT NULL,"
        "task_done INTEGER NOT NULL DEFAULT 0,story_done INTEGER NOT NULL DEFAULT 0,"
        "UNIQUE(role_id,source,request_id,ordinal))");
}

template<class Database> bool Enqueue(Database* db, std::uint32_t role,
        const std::string& source, const std::string& request, int ordinal,
        std::uint16_t type, int value, int parameter) {
    if (!db || !role || source.empty() || request.empty() || ordinal < 0 ||
        !type || value <= 0 || parameter < 0) return false;
    const std::string sql = "INSERT INTO unity_global_event_journal"
        "(role_id,source,request_id,ordinal,type,value,parameter) VALUES(" +
        std::to_string(role) + "," + Quote(source) + "," + Quote(request) + "," +
        std::to_string(ordinal) + "," + std::to_string(type) + "," +
        std::to_string(value) + "," + std::to_string(parameter) + ")";
    return db->Query(sql.c_str());
}

// Some legacy protocols do not supply request IDs. Their state machine must
// already reject repeated actions; generate the journal identity in SQLite so
// independent processes and restarts cannot reuse an in-memory counter.
template<class Database> bool EnqueueGenerated(Database* db, std::uint32_t role,
        const std::string& source, std::uint16_t type, int value, int parameter) {
    if (!db || !role || source.empty() || !type || value <= 0 || parameter < 0) return false;
    const std::string sql = "INSERT INTO unity_global_event_journal"
        "(role_id,source,request_id,ordinal,type,value,parameter) VALUES(" +
        std::to_string(role) + "," + Quote(source) + ",lower(hex(randomblob(16))),0," +
        std::to_string(type) + "," + std::to_string(value) + "," + std::to_string(parameter) + ")";
    return db->Query(sql.c_str());
}

enum class ReadResult { Error, Empty, Found };
template<class Database> ReadResult Next(Database* db, std::uint32_t role, Entry& entry) {
    if (!db || !role) return ReadResult::Error;
    const std::string sql = "SELECT id,role_id,type,value,parameter,task_done,story_done "
        "FROM unity_global_event_journal WHERE role_id=" + std::to_string(role) +
        " AND (task_done=0 OR story_done=0) ORDER BY id LIMIT 1";
    if (!db->Query(sql.c_str())) return ReadResult::Error;
    char** row = db->GetRow();
    if (!row) return ReadResult::Empty;
    entry.id = std::strtoull(row[0], nullptr, 10);
    entry.role = static_cast<std::uint32_t>(std::strtoul(row[1], nullptr, 10));
    entry.type = static_cast<std::uint16_t>(std::strtoul(row[2], nullptr, 10));
    entry.value = std::atoi(row[3]); entry.parameter = std::atoi(row[4]);
    entry.taskDone = std::atoi(row[5]) != 0; entry.storyDone = std::atoi(row[6]) != 0;
    return ReadResult::Found;
}

enum class Consumer { Task, Story };
template<class Database> bool Acknowledge(Database* db, std::uint32_t role,
        std::uint64_t id, Consumer consumer) {
    if (!db || !role || !id) return false;
    const char* field = consumer == Consumer::Task ? "task_done" : "story_done";
    const std::string sql = std::string("UPDATE unity_global_event_journal SET ") + field +
        "=1 WHERE role_id=" + std::to_string(role) + " AND id=" + std::to_string(id) +
        " AND " + field + "=0";
    if (!db->Query(sql.c_str()) || !db->Query("SELECT changes()")) return false;
    char** row = db->GetRow();
    return row && std::atoi(row[0]) == 1;
}
}
