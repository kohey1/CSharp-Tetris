using System;

namespace TetrisApp.Core
{
    /// <summary>
    /// 维护单局游戏的核心状态与重力下落推进逻辑。
    /// </summary>
    public class GameState
    {
        private readonly Random _random;
        private readonly IScoringRule _scoringRule;
        private readonly PieceCatalog _catalog;

        public Board Board { get; }
        public Piece CurrentPiece { get; private set; }
        public Piece NextPiece { get; private set; }
        public int Score { get; private set; }
        public int LinesCleared { get; private set; }
        public int Level { get; private set; }
        public string ScoringRuleName => _scoringRule.Name;
        public bool IsPaused { get; private set; }
        public bool IsGameOver { get; private set; }

        public GameState(int? seed = null, IScoringRule? scoringRule = null, PieceCatalog? catalog = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
            _scoringRule = scoringRule ?? new StandardScoringRule();
            _catalog = catalog ?? PieceCatalog.CreateDefault();
            Board = new Board();
            Level = 1;
            CurrentPiece = _catalog.CreateRandom(_random);
            NextPiece = _catalog.CreateRandom(_random);
            IsGameOver = !Board.CanPlace(CurrentPiece, CurrentPiece.Row, CurrentPiece.Col);
        }

        /// <summary>
        /// 允许传入独立构建的棋盘与方块来创建游戏状态（便于测试或状态重放）。
        /// </summary>
        public GameState(
            Board board,
            Piece currentPiece,
            Piece nextPiece,
            int? seed = null,
            IScoringRule? scoringRule = null,
            PieceCatalog? catalog = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
            _scoringRule = scoringRule ?? new StandardScoringRule();
            _catalog = catalog ?? PieceCatalog.CreateDefault();
            Board = board.Clone();
            Level = 1;
            CurrentPiece = currentPiece.Clone();
            NextPiece = nextPiece.Clone();
            IsGameOver = !Board.CanPlace(CurrentPiece, CurrentPiece.Row, CurrentPiece.Col);
        }

        private GameState(GameState source)
        {
            _random = new Random(source._random.Next());
            _scoringRule = source._scoringRule;
            _catalog = source._catalog;
            Board = source.Board.Clone();
            CurrentPiece = source.CurrentPiece.Clone();
            NextPiece = source.NextPiece.Clone();
            Score = source.Score;
            LinesCleared = source.LinesCleared;
            Level = source.Level;
            IsPaused = source.IsPaused;
            IsGameOver = source.IsGameOver;
        }

        /// <summary>
        /// 返回当前游戏状态的完整深拷贝副本。
        /// </summary>
        public GameState Clone()
        {
            return new GameState(this);
        }

        /// <summary>
        /// 切换暂停状态（游戏未结束时有效）。
        /// </summary>
        public void TogglePause()
        {
            if (!IsGameOver)
            {
                IsPaused = !IsPaused;
            }
        }

        /// <summary>
        /// 推进一次重力下落：能下落则下移一格，否则固定、消行计分并切换下一块。
        /// </summary>
        public void StepGravity()
        {
            if (IsGameOver || IsPaused)
            {
                return;
            }

            if (Board.CanPlace(CurrentPiece, CurrentPiece.Row + 1, CurrentPiece.Col))
            {
                CurrentPiece.Row++;
                return;
            }

            Board.LockPiece(CurrentPiece);

            int cleared = Board.ClearFullLines();
            if (cleared > 0)
            {
                LinesCleared += cleared;
                Score += _scoringRule.CalculateScore(cleared, Level);
                Level = 1 + LinesCleared / 5;
            }

            CurrentPiece = NextPiece;
            CurrentPiece.Row = 0;
            CurrentPiece.Col = (Board.Width - CurrentPiece.Shape.GetLength(1)) / 2;
            NextPiece = _catalog.CreateRandom(_random);

            if (!Board.CanPlace(CurrentPiece, CurrentPiece.Row, CurrentPiece.Col))
            {
                IsGameOver = true;
            }
        }

        public bool TryMoveLeft()
        {
            return TryMove(0, -1);
        }

        public bool TryMoveRight()
        {
            return TryMove(0, 1);
        }

        public bool TryMoveDown()
        {
            return TryMove(1, 0);
        }

        /// <summary>
        /// 根据当前等级计算自动下落时间间隔（毫秒），随等级升高逐步加快。
        /// </summary>
        public int GetDropIntervalMs()
        {
            int interval = 500 - (Level - 1) * 50;
            return interval < 120 ? 120 : interval;
        }

        /// <summary>
        /// 硬降：将当前方块直接落到底部并立即固定。
        /// </summary>
        public void HardDrop()
        {
            if (IsGameOver || IsPaused)
            {
                return;
            }

            while (Board.CanPlace(CurrentPiece, CurrentPiece.Row + 1, CurrentPiece.Col))
            {
                CurrentPiece.Row++;
            }

            StepGravity();
        }

        /// <summary>
        /// 尝试顺时针旋转当前方块，若贴边则尝试左右微调 1 格（简易踢墙）。
        /// </summary>
        public bool TryRotateClockwise()
        {
            if (IsGameOver || IsPaused)
            {
                return false;
            }

            int[,] rotated = CurrentPiece.GetRotatedClockwise();
            // 兼容常规 1 格踢墙与贴右墙长条(I 型)旋转所需的向左偏移
            int[] kickOffsets = { 0, -1, 1, -2, 2, -3 };

            for (int i = 0; i < kickOffsets.Length; i++)
            {
                int targetCol = CurrentPiece.Col + kickOffsets[i];
                if (Board.CanPlace(rotated, CurrentPiece.Row, targetCol))
                {
                    CurrentPiece.SetShape(rotated);
                    CurrentPiece.Col = targetCol;
                    return true;
                }
            }

            return false;
        }

        private bool TryMove(int deltaRow, int deltaCol)
        {
            if (IsGameOver || IsPaused)
            {
                return false;
            }

            int targetRow = CurrentPiece.Row + deltaRow;
            int targetCol = CurrentPiece.Col + deltaCol;

            if (!Board.CanPlace(CurrentPiece, targetRow, targetCol))
            {
                return false;
            }

            CurrentPiece.Row = targetRow;
            CurrentPiece.Col = targetCol;
            return true;
        }
    }
}
