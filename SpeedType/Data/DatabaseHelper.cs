using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using Microsoft.Data.Sqlite;
using SpeedType.Models;

namespace SpeedType.Data
{
    public static class DatabaseHelper
    {
        public static string DbFilePath => Path.Combine(FileManager.DataDirectory, "speedtype.db");
        private static string ConnectionString => $"Data Source={DbFilePath}";

        public static void InitializeDatabase()
        {
            FileManager.EnsureDataDirectory();

            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();

                string createUsersTable = @"
                    CREATE TABLE IF NOT EXISTS Users (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Username TEXT NOT NULL UNIQUE,
                        PasswordHash TEXT NOT NULL,
                        FullName TEXT NOT NULL,
                        BirthDate TEXT NOT NULL,
                        SkillLevel TEXT NOT NULL,
                        AvatarColor TEXT NOT NULL,
                        MaxUnlockedLevel INTEGER NOT NULL DEFAULT 1,
                        CreatedAt TEXT NOT NULL
                    );";

                string createScoresTable = @"
                    CREATE TABLE IF NOT EXISTS GameScores (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        UserId INTEGER NOT NULL,
                        Username TEXT NOT NULL,
                        Level INTEGER NOT NULL,
                        Category TEXT NOT NULL,
                        CorrectWords INTEGER NOT NULL,
                        WrongWords INTEGER NOT NULL,
                        TotalWords INTEGER NOT NULL,
                        Accuracy REAL NOT NULL,
                        Wpm REAL NOT NULL,
                        Score INTEGER NOT NULL,
                        DurationSeconds INTEGER NOT NULL,
                        PassedLevel INTEGER NOT NULL,
                        PlayedAt TEXT NOT NULL,
                        FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
                    );";

                string createWordsTable = @"
                    CREATE TABLE IF NOT EXISTS WordBank (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Text TEXT NOT NULL,
                        Level INTEGER NOT NULL,
                        Category TEXT NOT NULL,
                        UNIQUE(Text, Level)
                    );";

                using (SqliteCommand cmd = new SqliteCommand(createUsersTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SqliteCommand cmd = new SqliteCommand(createScoresTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SqliteCommand cmd = new SqliteCommand(createWordsTable, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                SeedDefaultWords(conn);
                SeedDemoUserIfEmpty(conn);
            }
        }

        private static void SeedDemoUserIfEmpty(SqliteConnection conn)
        {
            using (SqliteCommand countCmd = new SqliteCommand("SELECT COUNT(*) FROM Users;", conn))
            {
                long count = (long)countCmd.ExecuteScalar();
                if (count > 0)
                {
                    return;
                }
            }

            string insertDemo = @"
                INSERT INTO Users (Username, PasswordHash, FullName, BirthDate, SkillLevel, AvatarColor, MaxUnlockedLevel, CreatedAt)
                VALUES ($username, $passwordHash, $fullName, $birthDate, $skillLevel, $avatarColor, 1, $createdAt);";

            using (SqliteCommand cmd = new SqliteCommand(insertDemo, conn))
            {
                cmd.Parameters.AddWithValue("$username", "demo");
                cmd.Parameters.AddWithValue("$passwordHash", SecurityHelper.HashPassword("1234"));
                cmd.Parameters.AddWithValue("$fullName", "Demo Oyuncu");
                cmd.Parameters.AddWithValue("$birthDate", "2004-05-15");
                cmd.Parameters.AddWithValue("$skillLevel", "Orta");
                cmd.Parameters.AddWithValue("$avatarColor", "Mavi");
                cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                cmd.ExecuteNonQuery();
            }
        }

        private static void SeedDefaultWords(SqliteConnection conn)
        {
            using (SqliteCommand countCmd = new SqliteCommand("SELECT COUNT(*) FROM WordBank;", conn))
            {
                long count = (long)countCmd.ExecuteScalar();
                if (count > 0)
                {
                    return;
                }
            }

            List<(string Text, int Level, string Category)> seedWords = new List<(string, int, string)>
            {
                // Seviye 1 - Günlük (Kısa & kolay kelimeler)
                ("elma", 1, "Günlük"), ("kalem", 1, "Günlük"), ("kitap", 1, "Günlük"),
                ("masa", 1, "Günlük"), ("okul", 1, "Günlük"), ("hız", 1, "Günlük"),
                ("oyun", 1, "Günlük"), ("zaman", 1, "Günlük"), ("güneş", 1, "Günlük"),
                ("bulut", 1, "Günlük"), ("deniz", 1, "Günlük"), ("yıldız", 1, "Günlük"),
                ("kapı", 1, "Günlük"), ("yol", 1, "Günlük"), ("ses", 1, "Günlük"),
                ("renk", 1, "Günlük"), ("mavi", 1, "Günlük"), ("yeşil", 1, "Günlük"),
                ("kahve", 1, "Günlük"), ("harf", 1, "Günlük"), ("sokak", 1, "Günlük"),
                ("defter", 1, "Günlük"), ("çanta", 1, "Günlük"), ("bahçe", 1, "Günlük"),

                // Seviye 1 - Bilişim (Kısa terimler)
                ("kod", 1, "Bilişim"), ("veri", 1, "Bilişim"), ("ekran", 1, "Bilişim"),
                ("fare", 1, "Bilişim"), ("dosya", 1, "Bilişim"), ("ağ", 1, "Bilişim"),
                ("buton", 1, "Bilişim"), ("form", 1, "Bilişim"), ("menü", 1, "Bilişim"),
                ("döngü", 1, "Bilişim"), ("sınıf", 1, "Bilişim"), ("bellek", 1, "Bilişim"),
                ("sunucu", 1, "Bilişim"), ("tablo", 1, "Bilişim"), ("satır", 1, "Bilişim"),
                ("sütun", 1, "Bilişim"), ("paket", 1, "Bilişim"), ("sistem", 1, "Bilişim"),

                // Seviye 2 - Günlük (Daha uzun kelimeler)
                ("bilgisayar", 2, "Günlük"), ("arkadaşlık", 2, "Günlük"), ("kütüphane", 2, "Günlük"),
                ("öğretmen", 2, "Günlük"), ("pencere", 2, "Günlük"), ("kelebek", 2, "Günlük"),
                ("yolculuk", 2, "Günlük"), ("mutluluk", 2, "Günlük"), ("başarı", 2, "Günlük"),
                ("hazırlık", 2, "Günlük"), ("gökyüzü", 2, "Günlük"), ("sabırsız", 2, "Günlük"),
                ("çalışkan", 2, "Günlük"), ("geliştirme", 2, "Günlük"), ("karakter", 2, "Günlük"),
                ("klavyede", 2, "Günlük"), ("yarışma", 2, "Günlük"), ("deneyim", 2, "Günlük"),
                ("sorumluluk", 2, "Günlük"), ("teknoloji", 2, "Günlük"), ("yetenek", 2, "Günlük"),

                // Seviye 2 - Bilişim (Orta-uzun terimler)
                ("algoritma", 2, "Bilişim"), ("veritabanı", 2, "Bilişim"), ("programlama", 2, "Bilişim"),
                ("değişken", 2, "Bilişim"), ("fonksiyon", 2, "Bilişim"), ("parametre", 2, "Bilişim"),
                ("derleyici", 2, "Bilişim"), ("uygulama", 2, "Bilişim"), ("güncelleme", 2, "Bilişim"),
                ("arayüz", 2, "Bilişim"), ("kullanıcı", 2, "Bilişim"), ("kimlik", 2, "Bilişim"),
                ("şifreleme", 2, "Bilişim"), ("grafikler", 2, "Bilişim"), ("bağlantı", 2, "Bilişim"),
                ("sorgulama", 2, "Bilişim"), ("işlemci", 2, "Bilişim"), ("kaydetmek", 2, "Bilişim"),

                // Seviye 3 - Günlük (Uzun / zor kelimeler)
                ("sürdürülebilirlik", 3, "Günlük"), ("olağanüstü", 3, "Günlük"),
                ("soruşturma", 3, "Günlük"), ("değerlendirme", 3, "Günlük"),
                ("karşılaştırma", 3, "Günlük"), ("gerçekleştirme", 3, "Günlük"),
                ("profesyonellik", 3, "Günlük"), ("organizasyon", 3, "Günlük"),
                ("iletilebilirlik", 3, "Günlük"), ("bilgilendirme", 3, "Günlük"),
                ("alışkanlıklarımız", 3, "Günlük"), ("yaratıcılık", 3, "Günlük"),

                // Seviye 3 - Bilişim (Uzun teknik kelimeler)
                ("nesneyönelimli", 3, "Bilişim"), ("kriptografi", 3, "Bilişim"),
                ("sanallaştırma", 3, "Bilişim"), ("senkronizasyon", 3, "Bilişim"),
                ("optimizasyon", 3, "Bilişim"), ("mikroservisler", 3, "Bilişim"),
                ("yapayzeka", 3, "Bilişim"), ("sibertehditler", 3, "Bilişim"),
                ("kimlikdoğrulama", 3, "Bilişim"), ("mikrodenetleyici", 3, "Bilişim"),
                ("görselleştirme", 3, "Bilişim"), ("otomasyon", 3, "Bilişim")
            };

            using (SqliteTransaction tx = conn.BeginTransaction())
            {
                using (SqliteCommand cmd = new SqliteCommand(
                    "INSERT OR IGNORE INTO WordBank (Text, Level, Category) VALUES ($text, $level, $category);", conn, tx))
                {
                    SqliteParameter pText = cmd.Parameters.Add("$text", SqliteType.Text);
                    SqliteParameter pLevel = cmd.Parameters.Add("$level", SqliteType.Integer);
                    SqliteParameter pCategory = cmd.Parameters.Add("$category", SqliteType.Text);

                    foreach (var item in seedWords)
                    {
                        pText.Value = item.Text;
                        pLevel.Value = item.Level;
                        pCategory.Value = item.Category;
                        cmd.ExecuteNonQuery();
                    }
                }
                tx.Commit();
            }
        }

        public static bool RegisterUser(User user, string plainPassword, out string errorMessage)
        {
            errorMessage = string.Empty;
            try
            {
                using (SqliteConnection conn = new SqliteConnection(ConnectionString))
                {
                    conn.Open();
                    string sql = @"
                        INSERT INTO Users (Username, PasswordHash, FullName, BirthDate, SkillLevel, AvatarColor, MaxUnlockedLevel, CreatedAt)
                        VALUES ($username, $passwordHash, $fullName, $birthDate, $skillLevel, $avatarColor, 1, $createdAt);";

                    using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("$username", user.Username.Trim());
                        cmd.Parameters.AddWithValue("$passwordHash", SecurityHelper.HashPassword(plainPassword));
                        cmd.Parameters.AddWithValue("$fullName", user.FullName.Trim());
                        cmd.Parameters.AddWithValue("$birthDate", user.BirthDate.ToString("yyyy-MM-dd"));
                        cmd.Parameters.AddWithValue("$skillLevel", user.SkillLevel);
                        cmd.Parameters.AddWithValue("$avatarColor", user.AvatarColor);
                        cmd.Parameters.AddWithValue("$createdAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
            {
                errorMessage = "Bu kullanıcı adı zaten kayıtlı. Lütfen başka bir kullanıcı adı seçin.";
                return false;
            }
            catch (Exception ex)
            {
                errorMessage = "Kayıt sırasında hata oluştu: " + ex.Message;
                return false;
            }
        }

        public static User AuthenticateUser(string username, string plainPassword)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                string sql = "SELECT * FROM Users WHERE Username = $username LIMIT 1;";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$username", username.Trim());
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            return null;
                        }

                        string storedHash = reader["PasswordHash"].ToString();
                        if (!SecurityHelper.VerifyPassword(plainPassword, storedHash))
                        {
                            return null;
                        }

                        return ReadUser(reader);
                    }
                }
            }
        }

        public static void UpdateUnlockedLevel(int userId, int newLevel)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    UPDATE Users
                    SET MaxUnlockedLevel = CASE WHEN MaxUnlockedLevel < $level THEN $level ELSE MaxUnlockedLevel END
                    WHERE Id = $id;";
                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$level", newLevel);
                    cmd.Parameters.AddWithValue("$id", userId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static User GetUserById(int userId)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand("SELECT * FROM Users WHERE Id = $id LIMIT 1;", conn))
                {
                    cmd.Parameters.AddWithValue("$id", userId);
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        return reader.Read() ? ReadUser(reader) : null;
                    }
                }
            }
        }

        public static int SaveGameScore(GameScore score)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    INSERT INTO GameScores
                        (UserId, Username, Level, Category, CorrectWords, WrongWords, TotalWords, Accuracy, Wpm, Score, DurationSeconds, PassedLevel, PlayedAt)
                    VALUES
                        ($userId, $username, $level, $category, $correct, $wrong, $total, $accuracy, $wpm, $score, $duration, $passed, $playedAt);
                    SELECT last_insert_rowid();";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$userId", score.UserId);
                    cmd.Parameters.AddWithValue("$username", score.Username);
                    cmd.Parameters.AddWithValue("$level", score.Level);
                    cmd.Parameters.AddWithValue("$category", score.Category);
                    cmd.Parameters.AddWithValue("$correct", score.CorrectWords);
                    cmd.Parameters.AddWithValue("$wrong", score.WrongWords);
                    cmd.Parameters.AddWithValue("$total", score.TotalWords);
                    cmd.Parameters.AddWithValue("$accuracy", score.Accuracy);
                    cmd.Parameters.AddWithValue("$wpm", score.Wpm);
                    cmd.Parameters.AddWithValue("$score", score.Score);
                    cmd.Parameters.AddWithValue("$duration", score.DurationSeconds);
                    cmd.Parameters.AddWithValue("$passed", score.PassedLevel ? 1 : 0);
                    cmd.Parameters.AddWithValue("$playedAt", score.PlayedAt.ToString("yyyy-MM-dd HH:mm:ss"));

                    long newId = (long)cmd.ExecuteScalar();
                    return (int)newId;
                }
            }
        }

        public static List<GameScore> GetGameScores(int? userId = null, int? level = null, bool onlyPassed = false)
        {
            List<GameScore> list = new List<GameScore>();
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                List<string> conditions = new List<string>();
                if (userId.HasValue)
                {
                    conditions.Add("UserId = $userId");
                }
                if (level.HasValue && level.Value > 0)
                {
                    conditions.Add("Level = $level");
                }
                if (onlyPassed)
                {
                    conditions.Add("PassedLevel = 1");
                }

                string whereClause = conditions.Count > 0 ? "WHERE " + string.Join(" AND ", conditions) : string.Empty;
                string sql = $"SELECT * FROM GameScores {whereClause} ORDER BY PlayedAt DESC, Id DESC;";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    if (userId.HasValue)
                    {
                        cmd.Parameters.AddWithValue("$userId", userId.Value);
                    }
                    if (level.HasValue && level.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("$level", level.Value);
                    }

                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new GameScore
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                UserId = Convert.ToInt32(reader["UserId"]),
                                Username = reader["Username"].ToString(),
                                Level = Convert.ToInt32(reader["Level"]),
                                Category = reader["Category"].ToString(),
                                CorrectWords = Convert.ToInt32(reader["CorrectWords"]),
                                WrongWords = Convert.ToInt32(reader["WrongWords"]),
                                TotalWords = Convert.ToInt32(reader["TotalWords"]),
                                Accuracy = Convert.ToDouble(reader["Accuracy"], CultureInfo.InvariantCulture),
                                Wpm = Convert.ToDouble(reader["Wpm"], CultureInfo.InvariantCulture),
                                Score = Convert.ToInt32(reader["Score"]),
                                DurationSeconds = Convert.ToInt32(reader["DurationSeconds"]),
                                PassedLevel = Convert.ToInt32(reader["PassedLevel"]) == 1,
                                PlayedAt = ParseDateTime(reader["PlayedAt"].ToString())
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static bool DeleteGameScore(int scoreId)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand("DELETE FROM GameScores WHERE Id = $id;", conn))
                {
                    cmd.Parameters.AddWithValue("$id", scoreId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static (int TotalGames, int BestScore, double AvgAccuracy, double BestWpm) GetUserSummary(int userId)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                string sql = @"
                    SELECT
                        COUNT(*) AS TotalGames,
                        COALESCE(MAX(Score), 0) AS BestScore,
                        COALESCE(AVG(Accuracy), 0) AS AvgAccuracy,
                        COALESCE(MAX(Wpm), 0) AS BestWpm
                    FROM GameScores
                    WHERE UserId = $userId;";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$userId", userId);
                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                Convert.ToInt32(reader["TotalGames"]),
                                Convert.ToInt32(reader["BestScore"]),
                                Convert.ToDouble(reader["AvgAccuracy"], CultureInfo.InvariantCulture),
                                Convert.ToDouble(reader["BestWpm"], CultureInfo.InvariantCulture)
                            );
                        }
                    }
                }
            }
            return (0, 0, 0, 0);
        }

        public static List<string> GetWordsForGame(int level, string category)
        {
            List<string> words = new List<string>();
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                bool filterCategory = !string.IsNullOrWhiteSpace(category) && category != "Karışık";
                string sql = filterCategory
                    ? "SELECT Text FROM WordBank WHERE Level = $level AND Category = $category;"
                    : "SELECT Text FROM WordBank WHERE Level = $level;";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("$level", level);
                    if (filterCategory)
                    {
                        cmd.Parameters.AddWithValue("$category", category);
                    }

                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            words.Add(reader["Text"].ToString());
                        }
                    }
                }

                // Kategori filtresi çok az kelime döndürdüyse aynı seviyedeki tüm kelimeleri ekle
                if (words.Count < 8 && filterCategory)
                {
                    using (SqliteCommand fallback = new SqliteCommand("SELECT Text FROM WordBank WHERE Level = $level;", conn))
                    {
                        fallback.Parameters.AddWithValue("$level", level);
                        using (SqliteDataReader reader = fallback.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string w = reader["Text"].ToString();
                                if (!words.Contains(w))
                                {
                                    words.Add(w);
                                }
                            }
                        }
                    }
                }
            }
            return words;
        }

        public static List<WordItem> GetAllWords(int? levelFilter = null)
        {
            List<WordItem> list = new List<WordItem>();
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                string sql = (levelFilter.HasValue && levelFilter.Value > 0)
                    ? "SELECT * FROM WordBank WHERE Level = $level ORDER BY Level, Category, Text;"
                    : "SELECT * FROM WordBank ORDER BY Level, Category, Text;";

                using (SqliteCommand cmd = new SqliteCommand(sql, conn))
                {
                    if (levelFilter.HasValue && levelFilter.Value > 0)
                    {
                        cmd.Parameters.AddWithValue("$level", levelFilter.Value);
                    }

                    using (SqliteDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new WordItem
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Text = reader["Text"].ToString(),
                                Level = Convert.ToInt32(reader["Level"]),
                                Category = reader["Category"].ToString()
                            });
                        }
                    }
                }
            }
            return list;
        }

        public static bool AddWord(string text, int level, string category)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return false;
            }

            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand(
                    "INSERT OR IGNORE INTO WordBank (Text, Level, Category) VALUES ($text, $level, $category);", conn))
                {
                    cmd.Parameters.AddWithValue("$text", text.Trim());
                    cmd.Parameters.AddWithValue("$level", level);
                    cmd.Parameters.AddWithValue("$category", string.IsNullOrWhiteSpace(category) ? "Günlük" : category.Trim());
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public static bool DeleteWord(int wordId)
        {
            using (SqliteConnection conn = new SqliteConnection(ConnectionString))
            {
                conn.Open();
                using (SqliteCommand cmd = new SqliteCommand("DELETE FROM WordBank WHERE Id = $id;", conn))
                {
                    cmd.Parameters.AddWithValue("$id", wordId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        private static User ReadUser(SqliteDataReader reader)
        {
            return new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                Username = reader["Username"].ToString(),
                PasswordHash = reader["PasswordHash"].ToString(),
                FullName = reader["FullName"].ToString(),
                BirthDate = ParseDateTime(reader["BirthDate"].ToString()),
                SkillLevel = reader["SkillLevel"].ToString(),
                AvatarColor = reader["AvatarColor"].ToString(),
                MaxUnlockedLevel = Convert.ToInt32(reader["MaxUnlockedLevel"]),
                CreatedAt = ParseDateTime(reader["CreatedAt"].ToString())
            };
        }

        private static DateTime ParseDateTime(string text)
        {
            if (DateTime.TryParse(text, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                return dt;
            }
            return DateTime.Now;
        }
    }
}
