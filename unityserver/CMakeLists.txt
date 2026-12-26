cmake_minimum_required(VERSION 3.16)
project(projectx_unity_server CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

file(GLOB SERVER_SRC CONFIGURE_DEPENDS
    "${CMAKE_CURRENT_SOURCE_DIR}/src/*.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/tinyxml/*.cpp"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu/*.cpp"
)

option(PROJECTX_EMBEDDED "Build the in-process single-player gameplay library" OFF)
if(PROJECTX_EMBEDDED)
    list(REMOVE_ITEM SERVER_SRC "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu/g_socket_server.cpp")
    add_library(kapai SHARED ${SERVER_SRC} embedded/session.cpp)
    set_target_properties(kapai PROPERTIES OUTPUT_NAME ProjectXGameplay)
    target_compile_definitions(kapai PRIVATE PROJECTX_EMBEDDED=1)
    if(MSVC)
        target_compile_options(kapai PRIVATE /MP4)
    endif()
else()
    add_executable(kapai ${SERVER_SRC})
endif()
add_executable(kapai_garden_growth_tests tests/garden_growth_tests.cpp)
add_executable(kapai_spirit_bonus_tests tests/spirit_bonus_tests.cpp)
enable_testing()
add_executable(kapai_global_event_rules_tests tests/global_event_rules_tests.cpp)
add_test(NAME global_event_rules COMMAND kapai_global_event_rules_tests)
add_executable(kapai_reward_rules_tests tests/reward_rules_tests.cpp)
add_test(NAME reward_rules COMMAND kapai_reward_rules_tests)
add_test(NAME garden_growth COMMAND kapai_garden_growth_tests)
add_test(NAME spirit_bonus COMMAND kapai_spirit_bonus_tests)
add_executable(kapai_library_rules_tests tests/library_rules_tests.cpp)
add_test(NAME library_rules COMMAND kapai_library_rules_tests)
add_executable(kapai_alchemy_math_tests tests/alchemy_math_tests.cpp)
add_test(NAME alchemy_math COMMAND kapai_alchemy_math_tests)
target_compile_definitions(kapai PRIVATE PROJECTX_UNITY_SERVER=1)

if(MSVC)
    target_compile_options(kapai_reward_rules_tests PRIVATE /utf-8)
    target_compile_options(kapai PRIVATE /utf-8 /FS)
    target_compile_options(kapai_library_rules_tests PRIVATE /utf-8)
    if(NOT PROJECTX_EMBEDDED)
        target_link_options(kapai PRIVATE /STACK:67108864)
    endif()
    target_compile_options(kapai PRIVATE /FI"${CMAKE_CURRENT_SOURCE_DIR}/src/win_compat.h")
    target_compile_definitions(kapai PRIVATE WIN32_LEAN_AND_MEAN NOMINMAX _WINSOCKAPI_ _WINSOCK_DEPRECATED_NO_WARNINGS)
endif()

target_include_directories(kapai PRIVATE
    "${CMAKE_CURRENT_SOURCE_DIR}/src"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/tinyxml"
    "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu"
)

set(BOOST_ROOT "" CACHE PATH "Boost root directory")
find_package(Boost REQUIRED COMPONENTS thread system serialization)
target_link_libraries(kapai PRIVATE Boost::thread Boost::system Boost::serialization)

find_package(ZLIB REQUIRED)
target_link_libraries(kapai PRIVATE ZLIB::ZLIB)

find_package(OpenSSL QUIET)
if(OpenSSL_FOUND)
    target_link_libraries(kapai PRIVATE OpenSSL::Crypto)
endif()

if(WIN32 AND NOT PROJECTX_EMBEDDED)
    target_link_libraries(kapai PRIVATE ws2_32)
elseif(NOT WIN32)
    target_link_libraries(kapai PRIVATE pthread)
endif()

# Set these manually if CMake cannot find your local MySQL and Lua packages.
set(MYSQL_INCLUDE_DIR "" CACHE PATH "MySQL include directory")
set(MYSQL_LIBRARY "" CACHE FILEPATH "MySQL client library")
set(SQLITE3_INCLUDE_DIR "" CACHE PATH "SQLite include directory")
set(SQLITE3_LIBRARY "" CACHE FILEPATH "SQLite static library")
set(LUA_INCLUDE_DIR "" CACHE PATH "Lua 5.1/LuaJIT include directory")
set(LUA_LIBRARY "" CACHE FILEPATH "Lua 5.1/LuaJIT library")
option(KAPAI_BUILD_DATABASE_SMOKE "Build the standalone database adapter smoke test" OFF)

if(NOT EXISTS "${LUA_INCLUDE_DIR}/lua.h" OR NOT EXISTS "${LUA_LIBRARY}")
    message(FATAL_ERROR "Lua 5.1/LuaJIT headers and library are required. Use unityserver/tools/Build-UnityServer.ps1 or pass LUA_INCLUDE_DIR and LUA_LIBRARY explicitly.")
endif()

if(MYSQL_INCLUDE_DIR AND NOT PROJECTX_EMBEDDED)
    target_include_directories(kapai PRIVATE "${MYSQL_INCLUDE_DIR}")
endif()
if(MYSQL_LIBRARY AND NOT PROJECTX_EMBEDDED)
    target_link_libraries(kapai PRIVATE "${MYSQL_LIBRARY}")
endif()
if(SQLITE3_INCLUDE_DIR AND SQLITE3_LIBRARY)
    target_include_directories(kapai PRIVATE "${SQLITE3_INCLUDE_DIR}")
    target_link_libraries(kapai PRIVATE "${SQLITE3_LIBRARY}")
    target_compile_definitions(kapai PRIVATE GYU_ENABLE_SQLITE=1)
    if(PROJECTX_EMBEDDED AND WIN32)
        add_executable(offline_slot_lifecycle EXCLUDE_FROM_ALL tests/offline_slot_lifecycle.cpp)
        target_include_directories(offline_slot_lifecycle PRIVATE "${SQLITE3_INCLUDE_DIR}")
        target_link_libraries(offline_slot_lifecycle PRIVATE "${SQLITE3_LIBRARY}")
        target_link_options(offline_slot_lifecycle PRIVATE /STACK:67108864)
        add_dependencies(offline_slot_lifecycle kapai)
        add_test(NAME offline_slot_lifecycle COMMAND offline_slot_lifecycle
            $<TARGET_FILE:kapai> "${CMAKE_CURRENT_SOURCE_DIR}/config"
            "${CMAKE_CURRENT_SOURCE_DIR}/sql/sqlite/001_initial_schema.sql")
    endif()
    add_executable(kapai_global_event_journal_tests tests/global_event_journal_tests.cpp)
    target_include_directories(kapai_global_event_journal_tests PRIVATE "${SQLITE3_INCLUDE_DIR}")
    target_link_libraries(kapai_global_event_journal_tests PRIVATE "${SQLITE3_LIBRARY}")
    add_test(NAME global_event_journal COMMAND kapai_global_event_journal_tests)
endif()
if(LUA_INCLUDE_DIR)
    target_include_directories(kapai PRIVATE "${LUA_INCLUDE_DIR}")
endif()
if(LUA_LIBRARY)
    target_link_libraries(kapai PRIVATE "${LUA_LIBRARY}")
endif()

if(KAPAI_BUILD_DATABASE_SMOKE)
    if(NOT SQLITE3_INCLUDE_DIR OR NOT SQLITE3_LIBRARY)
        message(FATAL_ERROR "KAPAI_BUILD_DATABASE_SMOKE requires SQLITE3_INCLUDE_DIR and SQLITE3_LIBRARY")
    endif()
    add_executable(kapai_database_smoke
        "${CMAKE_CURRENT_SOURCE_DIR}/tests/database_smoke.cpp"
        "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu/g_database.cpp"
        "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu/g_utility.cpp"
    )
    target_include_directories(kapai_database_smoke PRIVATE
        "${CMAKE_CURRENT_SOURCE_DIR}/src"
        "${CMAKE_CURRENT_SOURCE_DIR}/src/gyu"
        "${MYSQL_INCLUDE_DIR}"
        "${SQLITE3_INCLUDE_DIR}"
    )
    target_compile_definitions(kapai_database_smoke PRIVATE GYU_ENABLE_SQLITE=1)
    target_link_libraries(kapai_database_smoke PRIVATE Boost::thread Boost::system "${MYSQL_LIBRARY}" "${SQLITE3_LIBRARY}")
    if(ZLIB_FOUND)
        target_link_libraries(kapai_database_smoke PRIVATE ZLIB::ZLIB)
    endif()
    if(OpenSSL_FOUND)
        target_link_libraries(kapai_database_smoke PRIVATE OpenSSL::Crypto)
    endif()
    if(WIN32)
        target_link_libraries(kapai_database_smoke PRIVATE ws2_32)
    endif()
    if(MSVC)
        target_compile_options(kapai_database_smoke PRIVATE /utf-8 /FS /FI"${CMAKE_CURRENT_SOURCE_DIR}/src/win_compat.h")
        target_compile_definitions(kapai_database_smoke PRIVATE WIN32_LEAN_AND_MEAN NOMINMAX)
    endif()
endif()
