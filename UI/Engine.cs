using System.Runtime.InteropServices;

namespace TicTacToe
{
    static class Engine
    {
        [DllImport("libTicTacToeEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void InitializeBoard();

        [DllImport("libTicTacToeEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        [return: MarshalAs(UnmanagedType.I1)]
        public static extern bool MakeMove(int row, int col); // true = successful

        [DllImport("libTicTacToeEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int CheckWinner(); // 0=continue,1=X won,2=O won,3=draw

        [DllImport("libTicTacToeEngine.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern void GetBestMove(ref int row, ref int col);
    }
}
