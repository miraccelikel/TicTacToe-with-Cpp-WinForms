#include "TicTacToeEngine.h"
#include <algorithm>

using namespace std;

static char board[3][3];


// Internal function to check winner on given board
char checkWinnerInternal(char b[3][3]) {

    // Rows
    for (int i = 0; i < 3; i++)
        if (b[i][0] != ' ' && b[i][0] == b[i][1] && b[i][1] == b[i][2])
            return b[i][0];

    // Columns
    for (int i = 0; i < 3; i++)
        if (b[0][i] != ' ' && b[0][i] == b[1][i] && b[1][i] == b[2][i])
            return b[0][i];

    // Diagonals
    if (b[0][0] != ' ' && b[0][0] == b[1][1] && b[1][1] == b[2][2])
        return b[0][0];

    if (b[0][2] != ' ' && b[0][2] == b[1][1] && b[1][1] == b[2][0])
        return b[0][2];

    // Draw check
    bool movesLeft = false;
    for (int i = 0; i < 3; i++)
        for (int j = 0; j < 3; j++)
            if (b[i][j] == ' ')
                movesLeft = true;

    if (!movesLeft)
        return 'D';

    return ' ';
}


// Alpha-Beta Minimax
int minimaxAB(char b[3][3], bool isMax, int alpha, int beta) {

    char winner = checkWinnerInternal(b);

    if (winner == 'X') return -1;
    if (winner == 'O') return 1;
    if (winner == 'D') return 0;

    if (isMax) { // O (computer)
        int best = -1000;

        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                if (b[i][j] == ' ') {

                    b[i][j] = 'O';
                    int val = minimaxAB(b, false, alpha, beta);
                    b[i][j] = ' ';

                    best = max(best, val);
                    alpha = max(alpha, best);

                    if (beta <= alpha)
                        break;
                }
            }
        }
        return best;
    }
    else { // X (player)
        int best = 1000;

        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                if (b[i][j] == ' ') {

                    b[i][j] = 'X';
                    int val = minimaxAB(b, true, alpha, beta);
                    b[i][j] = ' ';

                    best = min(best, val);
                    beta = min(beta, best);

                    if (beta <= alpha)
                        break;
                }
            }
        }
        return best;
    }
}


// ================= DLL FUNCTIONS =================


void InitializeBoard() {
    for (int i = 0; i < 3; i++)
        for (int j = 0; j < 3; j++)
            board[i][j] = ' ';
}


bool MakeMove(int row, int col) {

    if (row < 0 || row > 2 || col < 0 || col > 2)
        return false;

    if (board[row][col] != ' ')
        return false;

    board[row][col] = 'X';
    return true;
}


int CheckWinner() {

    char result = checkWinnerInternal(board);

    if (result == 'X') return 1;
    if (result == 'O') return 2;
    if (result == 'D') return 3;

    return 0;
}


void GetBestMove(int* row, int* col) {

    int bestVal = -1000;
    int moveRow = -1;
    int moveCol = -1;

    for (int i = 0; i < 3; i++) {
        for (int j = 0; j < 3; j++) {

            if (board[i][j] == ' ') {

                board[i][j] = 'O';

                int moveVal = minimaxAB(board, false, -1000, 1000);

                board[i][j] = ' ';

                if (moveVal > bestVal) {
                    bestVal = moveVal;
                    moveRow = i;
                    moveCol = j;
                }
            }
        }
    }

    if (moveRow != -1) {
        board[moveRow][moveCol] = 'O';
    }

    *row = moveRow;
    *col = moveCol;
}
