cmake_minimum_required(VERSION 3.31)
project(Database_S6)

set(CMAKE_CXX_STANDARD 20)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

add_subdirectory(associative_container)
add_executable(Database_S6 main.cpp)

target_link_libraries(
        Database_S6
        PRIVATE
        associative_container
        search_tree
        b_tree)