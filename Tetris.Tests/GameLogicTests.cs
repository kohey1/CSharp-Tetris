using System;
using System.IO;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using TetrisApp.Core;

namespace Tetris.Tests
{
    [TestClass]
    public class GameLogicTests
    {
        [TestMethod]
        public void Board_Dimensions_ShouldBe12By16()
        {
            Assert.AreEqual(12, Board.Width);
            Assert.AreEqual(16, Board.Height);
        }

        [TestMethod]
        public void Board_CanPlace_ShouldDetectBoundariesAndCollision()
        {
            Board board = new Board();
            int[,] block = new int[,]
            {
                { 1, 1 },
                { 1, 1 }
            };

            Assert.IsFalse(board.CanPlace(block, 0, -1));
            Assert.IsFalse(board.CanPlace(block, 0, Board.Width - 1));
            Assert.IsFalse(board.CanPlace(block, Board.Height - 1, 0));
            Assert.IsTrue(board.CanPlace(block, 0, 5));

            board.SetCell(1, 5, 2);
            Assert.IsFalse(board.CanPlace(block, 0, 5));
        }

        [TestMethod]
        public void Piece_RotateClockwise_ShouldRotateShapeAndWallKick()
        {
            int[,] iShape = new int[,]
            {
                { 1, 1, 1, 1 }
            };
            Piece piece = new Piece(1, iShape, 0, 4);
            int[,] rotated = piece.GetRotatedClockwise();

            Assert.AreEqual(4, rotated.GetLength(0));
            Assert.AreEqual(1, rotated.GetLength(1));

            // 测试贴近右边界时，旋转竖条为横条能触发踢墙向左调整
            Board board = new Board();
            int[,] verticalI = new int[,]
            {
                { 1 },
                { 1 },
                { 1 },
                { 1 }
            };
            Piece edgePiece = new Piece(1, verticalI, 2, Board.Width - 1);
            Piece nextPiece = new Piece(2, new int[,] { { 1, 1 }, { 1, 1 } }, 0, 5);
            GameState state = new GameState(board, edgePiece, nextPiece, seed: 1);

            bool rotatedOk = state.TryRotateClockwise();
            Assert.IsTrue(rotatedOk);
            Assert.AreEqual(1, state.CurrentPiece.Shape.GetLength(0));
            Assert.AreEqual(4, state.CurrentPiece.Shape.GetLength(1));
            Assert.IsTrue(state.CurrentPiece.Col < Board.Width - 1);
        }

        [TestMethod]
        public void Board_ClearFullLines_ShouldClearMultipleRowsAndShiftDown()
        {
            Board board = new Board();

            for (int c = 0; c < Board.Width; c++)
            {
                board.SetCell(14, c, 1);
                board.SetCell(15, c, 2);
            }
            board.SetCell(13, 2, 5);

            int cleared = board.ClearFullLines();

            Assert.AreEqual(2, cleared);
            Assert.AreEqual(5, board.GetCell(15, 2));
            Assert.AreEqual(0, board.GetCell(0, 2));
            Assert.AreEqual(0, board.GetCell(1, 2));
        }

        [TestMethod]
        public void GameState_HardDropLineClear_ShouldAward100TimesLines()
        {
            Board board = new Board();
            for (int c = 0; c < 10; c++)
            {
                board.SetCell(14, c, 1);
                board.SetCell(15, c, 1);
            }

            int[,] oShape = new int[,]
            {
                { 1, 1 },
                { 1, 1 }
            };
            Piece current = new Piece(2, oShape, 0, 10);
            Piece next = new Piece(2, oShape, 0, 5);
            GameState state = new GameState(board, current, next, seed: 7);

            state.HardDrop();

            Assert.AreEqual(2, state.LinesCleared);
            Assert.AreEqual(200, state.Score);
        }

        [TestMethod]
        public void GameState_Clone_ShouldBeIndependentFromOriginal()
        {
            GameState original = new GameState(seed: 42);
            GameState copy = original.Clone();

            copy.HardDrop();

            Assert.AreEqual(0, original.CurrentPiece.Row);
            Assert.AreEqual(0, original.Score);
            Assert.IsFalse(HasAnyLockedCell(original.Board));
            Assert.IsTrue(HasAnyLockedCell(copy.Board));
        }

        [TestMethod]
        public void HighScoreStorage_SaveAndLoad_ShouldPersistXml()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tetris_test_{Guid.NewGuid():N}.xml");
            try
            {
                HighScoreStorage storage = new HighScoreStorage(tempFile);
                storage.Save(600);

                int loaded = storage.Load();
                string xmlContent = File.ReadAllText(tempFile);

                Assert.AreEqual(600, loaded);
                Assert.IsTrue(xmlContent.Contains("<HighScore>600</HighScore>"));
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [TestMethod]
        public void HighScoreStorage_CorruptedXml_ShouldReturnZeroSafely()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tetris_corrupt_{Guid.NewGuid():N}.xml");
            try
            {
                File.WriteAllText(tempFile, "<<<broken xml content");
                HighScoreStorage storage = new HighScoreStorage(tempFile);

                int loaded = storage.Load();

                Assert.AreEqual(0, loaded);
                Assert.IsFalse(string.IsNullOrEmpty(storage.LastStatusMessage));
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [TestMethod]
        public void HighScoreStorage_LockedFile_ShouldNotThrowOnLoadOrSave()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tetris_locked_{Guid.NewGuid():N}.xml");
            try
            {
                using (FileStream lockStream = new FileStream(tempFile, FileMode.Create, FileAccess.ReadWrite, FileShare.None))
                {
                    HighScoreStorage storage = new HighScoreStorage(tempFile);

                    int loaded = storage.Load();
                    bool saved = storage.Save(300);

                    Assert.AreEqual(0, loaded);
                    Assert.IsFalse(saved);
                    Assert.IsFalse(string.IsNullOrEmpty(storage.LastStatusMessage));
                }
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [TestMethod]
        public void ScoringRule_StandardAndLevelBonus_ShouldCalculateCorrectly()
        {
            IScoringRule standard = new StandardScoringRule();
            IScoringRule bonus = new LevelBonusScoringRule();

            Assert.AreEqual(200, standard.CalculateScore(2, 3));
            Assert.AreEqual(600, bonus.CalculateScore(2, 3));
            Assert.AreEqual(0, standard.CalculateScore(0, 3));
            Assert.AreEqual(0, bonus.CalculateScore(0, 3));
        }

        [TestMethod]
        public void GameState_CustomScoringRule_ShouldApplyWithoutChangingCore()
        {
            Board board = new Board();
            for (int c = 0; c < 10; c++)
            {
                board.SetCell(14, c, 1);
                board.SetCell(15, c, 1);
            }

            int[,] oShape = new int[,]
            {
                { 1, 1 },
                { 1, 1 }
            };
            Piece current = new Piece(2, oShape, 0, 10);
            Piece next = new Piece(2, oShape, 0, 5);
            IScoringRule customRule = new FixedBonusScoringRule();

            GameState state = new GameState(board, current, next, seed: 7, scoringRule: customRule);
            state.HardDrop();

            Assert.AreEqual(2, state.LinesCleared);
            Assert.AreEqual(500, state.Score);
        }

        private sealed class FixedBonusScoringRule : IScoringRule
        {
            public string Name => "测试规则";

            public int CalculateScore(int linesCleared, int currentLevel)
            {
                return linesCleared * 250;
            }
        }

        [TestMethod]
        public void PieceCatalog_LoadFromJson_ShouldLoadCustomShape()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tetris_shapes_{Guid.NewGuid():N}.json");
            try
            {
                string json = """
                {
                  "shapes": [
                    { "name": "MiniL", "matrix": [[1, 0], [1, 1]] }
                  ]
                }
                """;
                File.WriteAllText(tempFile, json);

                PieceCatalog catalog = PieceCatalog.LoadFromFile(tempFile);
                Piece piece = catalog.CreateRandom(new Random(1));

                Assert.AreEqual(1, catalog.Count);
                Assert.AreEqual(2, piece.Shape.GetLength(0));
                Assert.AreEqual(2, piece.Shape.GetLength(1));
                Assert.AreEqual(0, piece.Shape[0, 1]);
                Assert.AreEqual(1, piece.Shape[1, 1]);
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        [TestMethod]
        public void PieceCatalog_CorruptedJson_ShouldFallbackToClassicShapes()
        {
            string tempFile = Path.Combine(Path.GetTempPath(), $"tetris_bad_shapes_{Guid.NewGuid():N}.json");
            try
            {
                File.WriteAllText(tempFile, "{ bad json ");
                PieceCatalog catalog = PieceCatalog.LoadFromFile(tempFile);

                Assert.AreEqual(7, catalog.Count);
                Assert.IsFalse(string.IsNullOrEmpty(catalog.LastStatusMessage));
            }
            finally
            {
                if (File.Exists(tempFile))
                {
                    File.Delete(tempFile);
                }
            }
        }

        private static bool HasAnyLockedCell(Board board)
        {
            for (int r = 0; r < Board.Height; r++)
            {
                for (int c = 0; c < Board.Width; c++)
                {
                    if (board.GetCell(r, c) != 0)
                    {
                        return true;
                    }
                }
            }
            return false;
        }
    }
}
