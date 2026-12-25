using System;

namespace SpeedType.Models
{
    public class GameScore
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Username { get; set; }
        public int Level { get; set; }
        public string Category { get; set; }
        public int CorrectWords { get; set; }
        public int WrongWords { get; set; }
        public int TotalWords { get; set; }
        public double Accuracy { get; set; }
        public double Wpm { get; set; }
        public int Score { get; set; }
        public int DurationSeconds { get; set; }
        public bool PassedLevel { get; set; }
        public DateTime PlayedAt { get; set; }
    }

    public class WordItem
    {
        public int Id { get; set; }
        public string Text { get; set; }
        public int Level { get; set; }
        public string Category { get; set; }
    }
}
