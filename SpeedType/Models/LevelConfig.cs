using System.Collections.Generic;

namespace SpeedType.Models
{
    public class LevelConfig
    {
        public int LevelNumber { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public int DurationSeconds { get; set; }
        public int RequiredCorrectWords { get; set; }
        public int PointsPerWord { get; set; }
        public double ScoreMultiplier { get; set; }

        public static List<LevelConfig> GetAllLevels()
        {
            return new List<LevelConfig>
            {
                new LevelConfig
                {
                    LevelNumber = 1,
                    Title = "Seviye 1 - Çırak Yazıcı",
                    Description = "Kısa ve temel kelimeler. 20 saniyede en az 5 doğru kelime yazarak Seviye 2'yi aç!",
                    DurationSeconds = 20,
                    RequiredCorrectWords = 5,
                    PointsPerWord = 20,
                    ScoreMultiplier = 1.0
                },
                new LevelConfig
                {
                    LevelNumber = 2,
                    Title = "Seviye 2 - Hızlı Klavye",
                    Description = "Daha uzun ve zorlayıcı kelimeler. 30 saniyede en az 7 doğru kelime yazarak Seviye 3'ü aç!",
                    DurationSeconds = 30,
                    RequiredCorrectWords = 7,
                    PointsPerWord = 35,
                    ScoreMultiplier = 1.5
                },
                new LevelConfig
                {
                    LevelNumber = 3,
                    Title = "Seviye 3 - Efsane (Bonus)",
                    Description = "En uzun günlük ve teknik kelimeler. 40 saniyede en az 9 doğru kelime yazarak ustalaş!",
                    DurationSeconds = 40,
                    RequiredCorrectWords = 9,
                    PointsPerWord = 50,
                    ScoreMultiplier = 2.0
                }
            };
        }

        public static LevelConfig GetLevel(int levelNumber)
        {
            foreach (LevelConfig level in GetAllLevels())
            {
                if (level.LevelNumber == levelNumber)
                {
                    return level;
                }
            }

            return GetAllLevels()[0];
        }

        public override string ToString()
        {
            return $"{Title} ({DurationSeconds} sn | Hedef: {RequiredCorrectWords})";
        }
    }
}
