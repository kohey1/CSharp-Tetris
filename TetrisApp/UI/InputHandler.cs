using System;

namespace TetrisApp.UI
{
    /// <summary>
    /// 将原始键盘按键映射为游戏操作指令。
    /// </summary>
    public enum GameAction
    {
        None,
        MoveLeft,
        MoveRight,
        MoveDown,
        Rotate,
        HardDrop,
        Pause,
        Restart,
        Quit
    }

    public static class InputHandler
    {
        public static GameAction ReadAction()
        {
            try
            {
                if (!Console.KeyAvailable)
                {
                    return GameAction.None;
                }

                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.LeftArrow:
                    case ConsoleKey.A:
                        return GameAction.MoveLeft;

                    case ConsoleKey.RightArrow:
                    case ConsoleKey.D:
                        return GameAction.MoveRight;

                    case ConsoleKey.DownArrow:
                    case ConsoleKey.S:
                        return GameAction.MoveDown;

                    case ConsoleKey.UpArrow:
                    case ConsoleKey.W:
                        return GameAction.Rotate;

                    case ConsoleKey.Spacebar:
                        return GameAction.HardDrop;

                    case ConsoleKey.P:
                        return GameAction.Pause;

                    case ConsoleKey.R:
                        return GameAction.Restart;

                    case ConsoleKey.Q:
                    case ConsoleKey.Escape:
                        return GameAction.Quit;

                    default:
                        return GameAction.None;
                }
            }
            catch
            {
                return GameAction.None;
            }
        }
    }
}
