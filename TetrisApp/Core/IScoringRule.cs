using System;

namespace TetrisApp.Core
{
    /// <summary>
    /// 计分规则接口：不修改核心游戏逻辑即可扩展不同的消行计分方式。
    /// </summary>
    public interface IScoringRule
    {
        string Name { get; }
        int CalculateScore(int linesCleared, int currentLevel);
    }

    /// <summary>
    /// 题目要求的基础计分规则：一次消除 k 行得 100 * k 分。
    /// </summary>
    public class StandardScoringRule : IScoringRule
    {
        public string Name => "标准(100*k)";

        public int CalculateScore(int linesCleared, int currentLevel)
        {
            return linesCleared > 0 ? 100 * linesCleared : 0;
        }
    }

    /// <summary>
    /// 扩展计分规则示例：随等级倍增（100 * k * 当前等级）。
    /// </summary>
    public class LevelBonusScoringRule : IScoringRule
    {
        public string Name => "等级加成(100*k*Lv)";

        public int CalculateScore(int linesCleared, int currentLevel)
        {
            if (linesCleared <= 0)
            {
                return 0;
            }

            int level = currentLevel < 1 ? 1 : currentLevel;
            return 100 * linesCleared * level;
        }
    }
}
