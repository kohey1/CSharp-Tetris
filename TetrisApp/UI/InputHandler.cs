using System;

namespace TetrisApp.UI
{
    /// <summary>
    /// 将原始键盘按键映射为游戏操作指令，并过滤非法输入与快速连按积压。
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
                int scanLimit = 16;
                while (Console.KeyAvailable && scanLimit > 0)
                {
                    scanLimit--;
                    ConsoleKeyInfo keyInfo = Console.ReadKey(true);

                    // 忽略 Ctrl / Alt 组合键，防止误触异常
                    if ((keyInfo.Modifiers & (ConsoleModifiers.Control | ConsoleModifiers.Alt)) != 0)
                    {
                        continue;
                    }

                    GameAction action = MapKey(keyInfo.Key);
                    if (action != GameAction.None)
                    {
                        DrainExcessKeys();
                        return action;
                    }
                }

                return GameAction.None;
            }
            catch
            {
                return GameAction.None;
            }
        }

        /// <summary>
        /// 清理多余的按键缓冲，避免长按或同时按下多键造成操作延迟与假死。
        /// </summary>
        private static void DrainExcessKeys()
        {
            int drainLimit = 16;
            while (Console.KeyAvailable && drainLimit > 0)
            {
                Console.ReadKey(true);
                drainLimit--;
            }
        }

        private static GameAction MapKey(ConsoleKey key)
        {
            switch (key)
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
    }
}
