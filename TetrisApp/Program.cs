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
            GameState state = new GameState();
            ConsoleRenderer renderer = new ConsoleRenderer();
            renderer.Initialize();
            renderer.Render(state);

            Stopwatch stopwatch = Stopwatch.StartNew();
            long lastDropMs = 0;
            const int dropIntervalMs = 500;

            while (!state.IsGameOver)
            {
                if (Console.KeyAvailable)
                {
                    ConsoleKeyInfo key = Console.ReadKey(true);
                    if (key.Key == ConsoleKey.Q || key.Key == ConsoleKey.Escape)
                    {
                        break;
                    }
                }

                long elapsedMs = stopwatch.ElapsedMilliseconds;
                if (elapsedMs - lastDropMs >= dropIntervalMs)
                {
                    state.StepGravity();
                    renderer.Render(state);
                    lastDropMs = elapsedMs;
                }

                Thread.Sleep(25);
            }

            renderer.Render(state);
            Console.WriteLine("游戏已结束，按任意键退出...");
            try
            {
                Console.ReadKey(true);
            }
            catch
            {
                // 忽略非交互终端异常
            }
        }
    }
}
