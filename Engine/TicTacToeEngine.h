//
// Created by MSI on 27.02.2026.
//

#pragma once

#ifdef __WIN32
#define DLL_EXPORT __declspec(dllexport)
#else
#define DLL_EXPORT
#endif

extern "C" {

    // Reset the board
    DLL_EXPORT void InitializeBoard();

    // Make move for player X
    // Returns true if move is valid
    DLL_EXPORT bool MakeMove(int row, int col);

    // Check winner
    // 0 = no winner
    // 1 = X won
    // 2 = O won
    // 3 = Draw
    DLL_EXPORT int CheckWinner();

    // Get best move for computer (O)
    DLL_EXPORT void GetBestMove(int* row, int* col);
}