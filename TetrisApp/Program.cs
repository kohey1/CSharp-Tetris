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

            IScoringRule scoringRule = SelectScoringRule(args);
            PieceCatalog catalog = PieceCatalog.LoadFromFile();
            HighScoreStorage highScoreStorage = new HighScoreStorage();
            int highScore = highScoreStorage.Load();

            GameState state = new GameState(scoringRule: scoringRule, catalog: catalog);
            ConsoleRenderer renderer = new ConsoleRenderer();
            renderer.Initialize();
            renderer.Render(state, highScore, BuildNoticeMessage(highScoreStorage, catalog));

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
                            state = new GameState(scoringRule: scoringRule, catalog: catalog);
                            lastDropMs = stopwatch.ElapsedMilliseconds;
                            renderer.Render(state, highScore, BuildNoticeMessage(highScoreStorage, catalog));
                        }

                        Thread.Sleep(25);
                        continue;
                    }

                    if (action == GameAction.Pause)
                    {
                        state.TogglePause();
                        lastDropMs = stopwatch.ElapsedMilliseconds;
                        renderer.Render(state, highScore, BuildNoticeMessage(highScoreStorage, catalog));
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
                            renderer.Render(state, highScore, BuildNoticeMessage(highScoreStorage, catalog));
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

        private static string BuildNoticeMessage(HighScoreStorage highScoreStorage, PieceCatalog catalog)
        {
            if (!string.IsNullOrEmpty(highScoreStorage.LastStatusMessage))
            {
                return highScoreStorage.LastStatusMessage;
            }
            return catalog.LastStatusMessage;
        }

        private static IScoringRule SelectScoringRule(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], "--bonus", StringComparison.OrdinalIgnoreCase))
                {
                    return new LevelBonusScoringRule();
                }
            }

            try
            {
                if (!Console.IsInputRedirected)
                {
                    Console.Clear();
                    Console.WriteLine("C# 俄罗斯方块 (.NET 10)");
                    Console.WriteLine("选择计分规则: [1/Enter] 标准 100*k (默认) | [2] 等级加成 100*k*Lv");
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.D2 || key.Key == ConsoleKey.NumPad2)
                    {
                        return new LevelBonusScoringRule();
                    }
                }
            }
            catch
            {
                // 非交互环境回退默认计分规则
            }

            return new StandardScoringRule();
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
