using System;
using System.Text;
using TetrisApp.Core;

namespace TetrisApp.UI
{
    /// <summary>
    /// 负责将 GameState 的棋盘、十六进制分数与下一块预览绘制到控制台。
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

        public void Render(GameState state, int highScore = 0)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("C# 俄罗斯方块 (12x16)");
            sb.AppendLine("+" + new string('-', Board.Width * 2) + "+");

            for (int r = 0; r < Board.Height; r++)
            {
                sb.Append('|');
                for (int c = 0; c < Board.Width; c++)
                {
                    bool occupied = state.Board.GetCell(r, c) != 0 || IsCellInPiece(state.CurrentPiece, r, c);
                    sb.Append(occupied ? "[]" : " .");
                }
                sb.Append('|');
                AppendSidePanel(sb, state, highScore, r);
                sb.AppendLine();
            }

            sb.AppendLine("+" + new string('-', Board.Width * 2) + "+");
            sb.AppendLine("操作: <-/-> 移动 | ↑ 旋转 | ↓ 软降 | Space 硬降 | P 暂停 | Q 退出");

            if (state.IsGameOver)
            {
                sb.AppendLine("=== GAME OVER (按 R 重开 / Q 退出) ===");
            }
            else if (state.IsPaused)
            {
                sb.AppendLine("=== 游戏已暂停 (按 P 继续) ===        ");
            }
            else
            {
                sb.AppendLine("                                      ");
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

        private static void AppendSidePanel(StringBuilder sb, GameState state, int highScore, int boardRow)
        {
            string info = string.Empty;

            switch (boardRow)
            {
                case 1:
                    info = $"分数 (HEX): 0x{state.Score:X}          ";
                    break;
                case 2:
                    info = $"最高分(HEX): 0x{highScore:X}          ";
                    break;
                case 3:
                    info = $"等级: {state.Level}  已消行数: {state.LinesCleared}     ";
                    break;
                case 5:
                    info = "下一个方块:";
                    break;
                case 6:
                case 7:
                case 8:
                case 9:
                    info = FormatPreviewRow(state.NextPiece, boardRow - 6);
                    break;
            }

            if (info.Length > 0)
            {
                sb.Append("   ").Append(info);
            }
        }

        private static string FormatPreviewRow(Piece nextPiece, int previewRow)
        {
            int rows = nextPiece.Shape.GetLength(0);
            int cols = nextPiece.Shape.GetLength(1);
            StringBuilder line = new StringBuilder(8);

            for (int c = 0; c < 4; c++)
            {
                bool filled = previewRow < rows && c < cols && nextPiece.Shape[previewRow, c] != 0;
                line.Append(filled ? "[]" : "  ");
            }

            return line.ToString();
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
