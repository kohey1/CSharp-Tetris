using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace TetrisApp.Core
{
    public class ShapeDefinition
    {
        public string Name { get; set; } = string.Empty;
        public int[][]? Matrix { get; set; }
    }

    public class ShapeConfigFile
    {
        public List<ShapeDefinition>? Shapes { get; set; }
    }

    /// <summary>
    /// 方块形状目录：支持从外部 shapes.json 加载自定义方块，异常时回退内置 7 种方块。
    /// </summary>
    public class PieceCatalog
    {
        private readonly List<int[,]> _templates;

        public int Count => _templates.Count;
        public string LastStatusMessage { get; private set; } = string.Empty;

        private PieceCatalog(List<int[,]> templates, string statusMessage = "")
        {
            _templates = templates;
            LastStatusMessage = statusMessage;
        }

        public static PieceCatalog CreateDefault()
        {
            return new PieceCatalog(ClassicShapes.GetAllTemplates());
        }

        public static PieceCatalog LoadFromFile(string? filePath = null)
        {
            string targetPath = string.IsNullOrWhiteSpace(filePath)
                ? Path.Combine(AppContext.BaseDirectory, "config", "shapes.json")
                : filePath;

            if (!File.Exists(targetPath))
            {
                return new PieceCatalog(
                    ClassicShapes.GetAllTemplates(),
                    "提示: 未找到 shapes.json，已使用内置 7 种方块");
            }

            try
            {
                string json = File.ReadAllText(targetPath);
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true,
                    ReadCommentHandling = JsonCommentHandling.Skip
                };

                ShapeConfigFile? config = JsonSerializer.Deserialize<ShapeConfigFile>(json, options);
                List<int[,]> validTemplates = new List<int[,]>();

                if (config != null && config.Shapes != null)
                {
                    for (int i = 0; i < config.Shapes.Count; i++)
                    {
                        int[,]? parsed = TryConvertMatrix(config.Shapes[i].Matrix);
                        if (parsed != null)
                        {
                            validTemplates.Add(parsed);
                        }
                    }
                }

                if (validTemplates.Count > 0)
                {
                    return new PieceCatalog(validTemplates);
                }

                return new PieceCatalog(
                    ClassicShapes.GetAllTemplates(),
                    "提示: shapes.json 无有效方块，已回退内置 7 种方块");
            }
            catch
            {
                return new PieceCatalog(
                    ClassicShapes.GetAllTemplates(),
                    "提示: shapes.json 配置异常，已回退内置 7 种方块");
            }
        }

        public Piece CreateRandom(Random random)
        {
            int index = random.Next(_templates.Count);
            int[,] shape = _templates[index];
            int startCol = (Board.Width - shape.GetLength(1)) / 2;
            if (startCol < 0)
            {
                startCol = 0;
            }

            return new Piece(index + 1, shape, 0, startCol);
        }

        private static int[,]? TryConvertMatrix(int[][]? matrix)
        {
            if (matrix == null || matrix.Length == 0 || matrix[0] == null || matrix[0].Length == 0)
            {
                return null;
            }

            int rows = matrix.Length;
            int cols = matrix[0].Length;
            if (rows > Board.Height || cols > Board.Width)
            {
                return null;
            }

            int[,] result = new int[rows, cols];
            bool hasCell = false;

            for (int r = 0; r < rows; r++)
            {
                if (matrix[r] == null || matrix[r].Length != cols)
                {
                    return null;
                }

                for (int c = 0; c < cols; c++)
                {
                    int val = matrix[r][c] != 0 ? 1 : 0;
                    result[r, c] = val;
                    if (val != 0)
                    {
                        hasCell = true;
                    }
                }
            }

            return hasCell ? result : null;
        }
    }
}
