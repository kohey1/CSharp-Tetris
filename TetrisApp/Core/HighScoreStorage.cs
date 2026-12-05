using System;
using System.IO;
using System.Xml;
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
    /// 使用 XML 文件在本地读取和保存历史最高分（内置损坏、占用、只读等异常降级处理）。
    /// </summary>
    public class HighScoreStorage
    {
        private readonly string _filePath;

        public string LastStatusMessage { get; private set; } = string.Empty;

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
                LastStatusMessage = string.Empty;
                return 0;
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(HighScoreRecord));
                using FileStream stream = new FileStream(_filePath, FileMode.Open, FileAccess.Read, FileShare.Read);
                HighScoreRecord? record = serializer.Deserialize(stream) as HighScoreRecord;
                LastStatusMessage = string.Empty;
                return record != null && record.HighScore > 0 ? record.HighScore : 0;
            }
            catch (InvalidOperationException)
            {
                LastStatusMessage = "提示: 存档 XML 已损坏，已安全重置为 0";
                return 0;
            }
            catch (XmlException)
            {
                LastStatusMessage = "提示: 存档 XML 格式错误，已安全重置为 0";
                return 0;
            }
            catch (UnauthorizedAccessException)
            {
                LastStatusMessage = "提示: 存档无读取权限，已按 0 分开始";
                return 0;
            }
            catch (IOException)
            {
                LastStatusMessage = "提示: 存档被占用或读取失败，已按 0 分开始";
                return 0;
            }
            catch
            {
                LastStatusMessage = "提示: 读取存档异常，已安全重置为 0";
                return 0;
            }
        }

        public bool Save(int score)
        {
            try
            {
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                XmlSerializer serializer = new XmlSerializer(typeof(HighScoreRecord));
                using FileStream stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None);
                serializer.Serialize(stream, new HighScoreRecord { HighScore = score });
                LastStatusMessage = string.Empty;
                return true;
            }
            catch (UnauthorizedAccessException)
            {
                LastStatusMessage = "提示: 目录只读或无写入权限，最高分仅本次有效";
                return false;
            }
            catch (IOException)
            {
                LastStatusMessage = "提示: 存档文件被占用，最高分暂存内存";
                return false;
            }
            catch
            {
                LastStatusMessage = "提示: 保存最高分失败，不影响继续游戏";
                return false;
            }
        }
    }
}
