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
            if (HasArg(args, "--bench"))
            {
                RunBenchmark();
                return;
            }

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

        private static bool HasArg(string[] args, string flag)
        {
            for (int i = 0; i < args.Length; i++)
            {
                if (string.Equals(args[i], flag, StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return false;
        }

        private static void RunBenchmark()
        {
            const int totalSteps = 10000;
            GameState state = new GameState(seed: 12345);

            // 预热 JIT，避免首次编译耗时干扰测量结果
            state.TryMoveLeft();
            state.TryRotateClockwise();
            state.StepGravity();
            state = new GameState(seed: 12345);

            Stopwatch sw = Stopwatch.StartNew();
            for (int i = 0; i < totalSteps; i++)
            {
                switch (i % 4)
                {
                    case 0:
                        state.TryMoveLeft();
                        break;
                    case 1:
                        state.TryMoveRight();
                        break;
                    case 2:
                        state.TryRotateClockwise();
                        break;
                    default:
                        state.StepGravity();
                        break;
                }

                if (state.IsGameOver)
                {
                    state = new GameState(seed: 12345 + i);
                }
            }
            sw.Stop();

            double totalMs = sw.Elapsed.TotalMilliseconds;
            double avgUs = (sw.Elapsed.TotalMilliseconds * 1000.0) / totalSteps;
            double stepsPerSec = totalSteps / sw.Elapsed.TotalSeconds;

            Console.WriteLine("=== 单帧核心逻辑性能基准 (--bench) ===");
            Console.WriteLine($"总步数: {totalSteps}");
            Console.WriteLine($"总耗时: {totalMs:F3} ms");
            Console.WriteLine($"平均单步逻辑耗时: {avgUs:F3} us");
            Console.WriteLine($"每秒处理步数: {stepsPerSec:F0} steps/sec");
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
