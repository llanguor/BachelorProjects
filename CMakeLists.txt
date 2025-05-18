cmake_minimum_required(VERSION 3.31)
project(Database_S6)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_subdirectory(db_server)
add_subdirectory(associative_container)
add_executable(Database_S6 main.cpp)
