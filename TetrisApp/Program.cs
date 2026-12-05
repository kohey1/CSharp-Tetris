using System;
using System.Diagnostics;
using System.Threading;
using TetrisApp.Core;
using TetrisApp.UI;

namespace TetrisApp
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            bool exitRequested = false;
            try
            {
                Console.CancelKeyPress += (sender, e) =>
                {
                    e.Cancel = true;
                    exitRequested = true;
                };
            }
            catch
            {
                // 忽略非交互环境事件绑定异常
            }

            HighScoreStorage highScoreStorage = new HighScoreStorage();
            int highScore = highScoreStorage.Load();

            GameState state = new GameState();
            ConsoleRenderer renderer = new ConsoleRenderer();
            renderer.Initialize();
            renderer.Render(state, highScore, highScoreStorage.LastStatusMessage);

            Stopwatch stopwatch = Stopwatch.StartNew();
            long lastDropMs = 0;

            try
            {
                while (!exitRequested)
                {
                    GameAction action = InputHandler.ReadAction();
                    if (action == GameAction.Quit)
                    {
                        break;
                    }

                    if (state.IsGameOver)
                    {
                        if (action == GameAction.Restart)
                        {
                            state = new GameState();
                            lastDropMs = stopwatch.ElapsedMilliseconds;
                            renderer.Render(state, highScore, highScoreStorage.LastStatusMessage);
                        }

                        Thread.Sleep(25);
                        continue;
                    }

                    if (action == GameAction.Pause)
                    {
                        state.TogglePause();
                        lastDropMs = stopwatch.ElapsedMilliseconds;
                        renderer.Render(state, highScore, highScoreStorage.LastStatusMessage);
                        Thread.Sleep(25);
                        continue;
                    }

                    if (!state.IsPaused)
                    {
                        bool stateChanged = ApplyAction(state, action);
                        if (action == GameAction.HardDrop)
                        {
                            // 硬降生成新方块后重置下落计时，避免新方块立刻下移
                            lastDropMs = stopwatch.ElapsedMilliseconds;
                        }

                        long elapsedMs = stopwatch.ElapsedMilliseconds;
                        int dropIntervalMs = state.GetDropIntervalMs();
                        if (elapsedMs - lastDropMs >= dropIntervalMs)
                        {
                            state.StepGravity();
                            lastDropMs = elapsedMs;
                            stateChanged = true;
                        }

                        if (state.Score > highScore)
                        {
                            highScore = state.Score;
                            highScoreStorage.Save(highScore);
                        }

                        if (stateChanged)
                        {
                            renderer.Render(state, highScore, highScoreStorage.LastStatusMessage);
                        }
                    }

                    Thread.Sleep(25);
                }
            }
            finally
            {
                renderer.RestoreCursor();
            }

            Console.WriteLine();
            Console.WriteLine("游戏已退出。");
        }

        private static bool ApplyAction(GameState state, GameAction action)
        {
            switch (action)
            {
                case GameAction.MoveLeft:
                    return state.TryMoveLeft();
                case GameAction.MoveRight:
                    return state.TryMoveRight();
                case GameAction.MoveDown:
                    return state.TryMoveDown();
                case GameAction.Rotate:
                    return state.TryRotateClockwise();
                case GameAction.HardDrop:
                    state.HardDrop();
                    return true;
                default:
                    return false;
            }
        }
    }
}
