using System;

namespace TetrisApp.Core
{
    /// <summary>
    /// 维护单局游戏的核心状态与重力下落推进逻辑。
    /// </summary>
    public class GameState
    {
        private readonly Random _random;

        public Board Board { get; }
        public Piece CurrentPiece { get; private set; }
        public bool IsGameOver { get; private set; }

        public GameState(int? seed = null)
        {
            _random = seed.HasValue ? new Random(seed.Value) : new Random();
            Board = new Board();
            CurrentPiece = ClassicShapes.CreateRandom(_random);
            IsGameOver = !Board.CanPlace(CurrentPiece, CurrentPiece.Row, CurrentPiece.Col);
        }

        /// <summary>
        /// 推进一次重力下落：能下落则下移一格，否则固定并生成新方块。
        /// </summary>
        public void StepGravity()
        {
            if (IsGameOver)
            {
                return;
            }

            if (Board.CanPlace(CurrentPiece, CurrentPiece.Row + 1, CurrentPiece.Col))
            {
                CurrentPiece.Row++;
                return;
            }

            Board.LockPiece(CurrentPiece);
            CurrentPiece = ClassicShapes.CreateRandom(_random);

            if (!Board.CanPlace(CurrentPiece, CurrentPiece.Row, CurrentPiece.Col))
            {
                IsGameOver = true;
            }
        }
    }
}
