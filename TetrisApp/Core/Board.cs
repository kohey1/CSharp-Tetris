using System;

namespace TetrisApp.Core
{
    /// <summary>
    /// 表示 12 列 x 16 行的俄罗斯方块游戏棋盘（纯逻辑，不依赖控制台）。
    /// </summary>
    public class Board
    {
        public const int Width = 12;
        public const int Height = 16;

        // 0 表示空位，正整数表示已落定方块的编号
        private readonly int[,] _cells = new int[Height, Width];

        public int GetCell(int row, int col)
        {
            if (!IsInside(row, col))
            {
                return -1;
            }
            return _cells[row, col];
        }

        public bool IsInside(int row, int col)
        {
            return row >= 0 && row < Height && col >= 0 && col < Width;
        }

        /// <summary>
        /// 判断指定形状矩阵放在 (targetRow, targetCol) 时是否合法（不越界且不与已有方块重叠）。
        /// </summary>
        public bool CanPlace(int[,] shape, int targetRow, int targetCol)
        {
            int rows = shape.GetLength(0);
            int cols = shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (shape[r, c] == 0)
                    {
                        continue;
                    }

                    int boardRow = targetRow + r;
                    int boardCol = targetCol + c;

                    if (!IsInside(boardRow, boardCol))
                    {
                        return false;
                    }

                    if (_cells[boardRow, boardCol] != 0)
                    {
                        return false;
                    }
                }
            }

            return true;
        }

        public bool CanPlace(Piece piece, int targetRow, int targetCol)
        {
            return CanPlace(piece.Shape, targetRow, targetCol);
        }

        /// <summary>
        /// 将当前方块固定写入棋盘格子中。
        /// </summary>
        public void LockPiece(Piece piece)
        {
            int rows = piece.Shape.GetLength(0);
            int cols = piece.Shape.GetLength(1);

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    if (piece.Shape[r, c] == 0)
                    {
                        continue;
                    }

                    int boardRow = piece.Row + r;
                    int boardCol = piece.Col + c;

                    if (IsInside(boardRow, boardCol))
                    {
                        _cells[boardRow, boardCol] = piece.TypeId;
                    }
                }
            }
        }
    }
}
