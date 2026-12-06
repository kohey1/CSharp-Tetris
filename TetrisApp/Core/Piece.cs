using System;
using System.Collections.Generic;

namespace TetrisApp.Core
{
    /// <summary>
    /// 表示一个正在下落的活动方块及其在棋盘上的位置。
    /// </summary>
    public class Piece
    {
        public int TypeId { get; }
        public int[,] Shape { get; private set; }
        public int Row { get; set; }
        public int Col { get; set; }

        public Piece(int typeId, int[,] shape, int row, int col)
        {
            TypeId = typeId;
            Shape = CopyMatrix(shape);
            Row = row;
            Col = col;
        }

        public Piece Clone()
        {
            return new Piece(TypeId, Shape, Row, Col);
        }

        /// <summary>
        /// 返回当前形状顺时针旋转 90 度后的新矩阵（不修改原矩阵）。
        /// </summary>
        public int[,] GetRotatedClockwise()
        {
            int rows = Shape.GetLength(0);
            int cols = Shape.GetLength(1);
            int[,] rotated = new int[cols, rows];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    rotated[c, rows - 1 - r] = Shape[r, c];
                }
            }

            return rotated;
        }

        public void SetShape(int[,] newShape)
        {
            Shape = CopyMatrix(newShape);
        }

        private static int[,] CopyMatrix(int[,] source)
        {
            int rows = source.GetLength(0);
            int cols = source.GetLength(1);
            int[,] copy = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    copy[r, c] = source[r, c];
                }
            }

            return copy;
        }
    }

    /// <summary>
    /// 内置 7 种经典俄罗斯方块模板。
    /// </summary>
    public static class ClassicShapes
    {
        private static readonly int[][,] Templates = new int[][,]
        {
            // 1: I 型
            new int[,]
            {
                { 1, 1, 1, 1 }
            },
            // 2: O 型
            new int[,]
            {
                { 1, 1 },
                { 1, 1 }
            },
            // 3: T 型
            new int[,]
            {
                { 0, 1, 0 },
                { 1, 1, 1 }
            },
            // 4: S 型
            new int[,]
            {
                { 0, 1, 1 },
                { 1, 1, 0 }
            },
            // 5: Z 型
            new int[,]
            {
                { 1, 1, 0 },
                { 0, 1, 1 }
            },
            // 6: J 型
            new int[,]
            {
                { 1, 0, 0 },
                { 1, 1, 1 }
            },
            // 7: L 型
            new int[,]
            {
                { 0, 0, 1 },
                { 1, 1, 1 }
            }
        };

        public static List<int[,]> GetAllTemplates()
        {
            List<int[,]> list = new List<int[,]>(Templates.Length);
            for (int i = 0; i < Templates.Length; i++)
            {
                list.Add(CopyTemplate(Templates[i]));
            }
            return list;
        }

        public static Piece CreateRandom(Random random)
        {
            int index = random.Next(Templates.Length);
            int[,] shape = Templates[index];
            int startCol = (Board.Width - shape.GetLength(1)) / 2;
            return new Piece(index + 1, shape, 0, startCol);
        }

        private static int[,] CopyTemplate(int[,] source)
        {
            int rows = source.GetLength(0);
            int cols = source.GetLength(1);
            int[,] copy = new int[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    copy[r, c] = source[r, c];
                }
            }

            return copy;
        }
    }
}
