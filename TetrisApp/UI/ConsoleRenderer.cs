using System;
using System.IO;
using System.Text;
using TetrisApp.Core;

namespace TetrisApp.UI
{
    /// <summary>
    /// 负责将 GameState 的棋盘、十六进制分数、下一块预览与异常提示安全绘制到控制台。
    /// </summary>
    public class ConsoleRenderer
    {
        private const int MinWindowWidth = 54;
        private const int MinWindowHeight = 22;

        private int _lastWidth = -1;
        private int _lastHeight = -1;
        private bool _wasTooSmall;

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

        public void RestoreCursor()
        {
            try
            {
                Console.CursorVisible = true;
            }
            catch
            {
                // 忽略非交互终端异常
            }
        }

        public void Render(GameState state, int highScore = 0, string? noticeMessage = null)
        {
            if (TryGetWindowSize(out int width, out int height))
            {
                if (width != _lastWidth || height != _lastHeight)
                {
                    _lastWidth = width;
                    _lastHeight = height;
                    SafeClear();
                }

                if (width < MinWindowWidth || height < MinWindowHeight)
                {
                    if (!_wasTooSmall)
                    {
                        _wasTooSmall = true;
                        SafeClear();
                    }

                    SafeSetCursorPosition(0, 0);
                    SafeWrite("窗口过小，请拉大窗口\n(至少需要 54x22)");
                    return;
                }

                if (_wasTooSmall)
                {
                    _wasTooSmall = false;
                    SafeClear();
                }
            }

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

            string paddedNotice = (noticeMessage ?? string.Empty).PadRight(48);
            sb.Append(paddedNotice);

            SafeSetCursorPosition(0, 0);
            SafeWrite(sb.ToString());
        }

        private static bool TryGetWindowSize(out int width, out int height)
        {
            try
            {
                width = Console.WindowWidth;
                height = Console.WindowHeight;
                return true;
            }
            catch
            {
                width = 0;
                height = 0;
                return false;
            }
        }

        private static void SafeClear()
        {
            try
            {
                Console.Clear();
            }
            catch
            {
                // 忽略非交互终端清屏异常
            }
        }

        private static void SafeSetCursorPosition(int left, int top)
        {
            try
            {
                Console.SetCursorPosition(left, top);
            }
            catch (ArgumentOutOfRangeException)
            {
                // 窗口缩放瞬间坐标越界时安全跳过
            }
            catch (IOException)
            {
                // 忽略终端流异常
            }
            catch
            {
                // 忽略其他非交互终端定位异常
            }
        }

        private static void SafeWrite(string text)
        {
            try
            {
                Console.Write(text);
            }
            catch (ArgumentOutOfRangeException)
            {
                // 忽略窗口瞬时缩小时的写入越界
            }
            catch (IOException)
            {
                // 忽略输出流异常
            }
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
                case 4:
                    info = $"规则: {state.ScoringRuleName}      ";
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
