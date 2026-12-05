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

        public void SetCell(int row, int col, int value)
        {
            if (IsInside(row, col))
            {
                _cells[row, col] = value;
            }
        }

        /// <summary>
        /// 创建当前棋盘的深拷贝副本，修改副本不会影响原棋盘。
        /// </summary>
        public Board Clone()
        {
            Board copy = new Board();
            for (int r = 0; r < Height; r++)
            {
                for (int c = 0; c < Width; c++)
                {
                    copy._cells[r, c] = _cells[r, c];
                }
            }
            return copy;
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

        /// <summary>
        /// 从底向上检查并消除所有填满的行，返回本次消除的总行数。
        /// </summary>
        public int ClearFullLines()
        {
            int clearedCount = 0;

            for (int row = Height - 1; row >= 0; row--)
            {
                if (IsRowFull(row))
                {
                    ShiftRowsDown(row);
                    clearedCount++;
                    // 下移后当前 row 变成了原本上一行的数据，需要重新检查同一索引
                    row++;
                }
            }

            return clearedCount;
        }

        private bool IsRowFull(int row)
        {
            for (int col = 0; col < Width; col++)
            {
                if (_cells[row, col] == 0)
                {
                    return false;
                }
            }
            return true;
        }

        private void ShiftRowsDown(int clearedRow)
        {
            for (int r = clearedRow; r > 0; r--)
            {
                for (int c = 0; c < Width; c++)
                {
                    _cells[r, c] = _cells[r - 1, c];
                }
            }

            for (int c = 0; c < Width; c++)
            {
                _cells[0, c] = 0;
            }
        }
    }
}
