# Tic-Tac-Toe (C++ Engine & C# WinForms UI)

This project is a hybrid desktop application developed using **C++** for performance-critical game logic and **C# (.NET 9.0 WinForms)** for a modern graphical user interface.

The two different languages communicate seamlessly using a Dynamic Link Library (DLL) and the `[DllImport]` attribute.

## 📂 Project Structure

```text
TicTacToe-with-Cpp-WinForms/
├── Engine/                   # C++ Game Engine
│   ├── CMakeLists.txt        # CMake configuration file
│   ├── TicTacToeEngine.h     # Header file containing game logic definitions
│   └── TicTacToeEngine.cpp   # Source code for the engine mechanics
├── UI/                       # C# WinForms User Interface
│   ├── TicTacToe.sln         # Visual Studio Solution file
│   ├── TicTacToe.csproj      # C# Project file
│   ├── Program.cs            # Main entry point for the UI
│   ├── Form1.cs              # Main game board form and UI events
│   └── Engine.cs             # C# wrapper for the C++ DLL (DllImport)
├── .gitignore                # Git ignore rules for build files
└── README.md                 # Project documentation
```
## 🛠️ Build and Run Instructions

In accordance with clean code principles and repository management, this project does not include pre-compiled `.dll` or `.exe` files. To run the project on your local machine, please follow these steps:

### 1. Building the Engine
1. Open the Engine folder with CLion or any CMake-supported C++ IDE.
2. Build the project.
3. Once the build is complete, locate the generated `libTicTacToeEngine.dll` file (usually found inside the cmake-build-debug or out/build folder).
* Manual Step: Copy this `libTicTacToeEngine.dll` file and paste it into the UI project's build directory (e.g., `UI/bin/Debug/net9.0-windows/`). (Note: You may need to build the C# project once to generate the bin folder).

### 2. Running the UI
1. Ensure the DLL file has been successfully generated and copied.
2. Open the `UI/TicTacToe.sln` solution file using Visual Studio 2022.
3. Set the WinForms project as the Startup Project.
4. Build the solution and press **Start** to run the game.

## 🚀 Developer
* **Miraç Çelikel** - Software Engineering Student