cmake_minimum_required(VERSION 3.31)
project(db_server)
#add_subdirectory(search_tree)

file(GLOB_RECURSE SOURCES CONFIGURE_DEPENDS
        src/*.cpp
)

file(GLOB_RECURSE HEADERS CONFIGURE_DEPENDS
        include/*.hpp
        include/*.h
        include/*.tpp
)

if(SOURCES)
    add_library(db_server ${SOURCES} ${HEADERS})
else()
    add_library(db_server ${HEADERS})
endif()

target_include_directories(db_server PUBLIC ./include)

#target_link_libraries(db_server PUBLIC trie)
#target_link_libraries(db_server PUBLIC tokenizer)

set_target_properties(
        db_server PROPERTIES
        VERSION 1.0
        DESCRIPTION "db server library"
        LANGUAGES CXX
        LINKER_LANGUAGE CXX
        CXX_STANDARD 20
        CXX_STANDARD_REQUIRED ON
        CXX_EXTENSIONS OFF)