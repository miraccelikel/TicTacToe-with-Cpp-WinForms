cmake_minimum_required(VERSION 3.15)
project(Engine)

# Set C++ standard
set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Create the DLL (Shared Library)
# Ensure TicTacToeEngine.h and TicTacToeEngine.cpp are in the same folder as this file
add_library(TicTacToeEngine SHARED
        TicTacToeEngine.h
        TicTacToeEngine.cpp
)

# Add Windows-specific definitions for exporting
if (WIN32)
    target_compile_definitions(TicTacToeEngine PRIVATE -DWIN32)
endif()