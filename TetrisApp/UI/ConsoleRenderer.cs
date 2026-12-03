using System;
using System.Text;
using TetrisApp.Core;

namespace TetrisApp.UI
{
    /// <summary>
    /// 负责将 GameState 的棋盘与活动方块绘制到控制台。
    /// </summary>
    public class ConsoleRenderer
    {
        public void Initialize()
        {
            try
            {
                Console.CursorVisible = false;
                Console.Clear();
            }
            catch
            {
                // 重定向输出或不支持隐藏光标的终端忽略异常
            }
        }

        public void Render(GameState state)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("C# 俄罗斯方块 (按 Q 退出)");
            sb.AppendLine("+" + new string('-', Board.Width * 2) + "+");

            for (int r = 0; r < Board.Height; r++)
            {
                sb.Append('|');
                for (int c = 0; c < Board.Width; c++)
                {
                    bool occupied = state.Board.GetCell(r, c) != 0 || IsCellInPiece(state.CurrentPiece, r, c);
                    sb.Append(occupied ? "[]" : " .");
                }
                sb.AppendLine("|");
            }

            sb.AppendLine("+" + new string('-', Board.Width * 2) + "+");

            if (state.IsGameOver)
            {
                sb.AppendLine("=== GAME OVER ===");
            }

            try
            {
                Console.SetCursorPosition(0, 0);
            }
            catch
            {
                // 忽略非交互终端定位异常
            }

            Console.Write(sb.ToString());
        }

        private static bool IsCellInPiece(Piece piece, int boardRow, int boardCol)
        {
            int localRow = boardRow - piece.Row;
            int localCol = boardCol - piece.Col;

            if (localRow < 0 || localRow >= piece.Shape.GetLength(0))
            {
                return false;
            }
            if (localCol < 0 || localCol >= piece.Shape.GetLength(1))
            {
                return false;
            }

            return piece.Shape[localRow, localCol] != 0;
        }
    }
}
