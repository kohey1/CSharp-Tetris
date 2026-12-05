using System;
using System.IO;
using System.Xml.Serialization;

namespace TetrisApp.Core
{
    /// <summary>
    /// 用于 XML 序列化的最高分数据结构。
    /// </summary>
    public class HighScoreRecord
    {
        public int HighScore { get; set; }
    }

    /// <summary>
    /// 使用 XML 文件在本地读取和保存历史最高分。
    /// </summary>
    public class HighScoreStorage
    {
        private readonly string _filePath;

        public HighScoreStorage(string? filePath = null)
        {
            _filePath = string.IsNullOrWhiteSpace(filePath)
                ? Path.Combine(AppContext.BaseDirectory, "highscore.xml")
                : filePath;
        }

        public int Load()
        {
            if (!File.Exists(_filePath))
            {
                return 0;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(HighScoreRecord));
                using FileStream stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                HighScoreRecord? record = serializer.Deserialize(stream) as HighScoreRecord;
                return record != null && record.HighScore > 0 ? record.HighScore : 0;
            }
            catch
            {
                return 0;
            }
        }

        public void Save(int score)
        {
            string? directory = Path.GetDirectoryName(_filePath);
            if (!string.IsNullOrEmpty(directory))
            {
                Directory.CreateDirectory(directory);
            }

            XmlSerializer serializer = new XmlSerializer(typeof(HighScoreRecord));
            using FileStream stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write);
            serializer.Serialize(stream, new HighScoreRecord { HighScore = score });
        }
    }
}

