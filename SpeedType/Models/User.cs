using System;

namespace SpeedType.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public DateTime BirthDate { get; set; }
        public string SkillLevel { get; set; }
        public string AvatarColor { get; set; }
        public int MaxUnlockedLevel { get; set; }
        public DateTime CreatedAt { get; set; }

        public User()
        {
            BirthDate = new DateTime(2004, 1, 1);
            SkillLevel = "Başlangıç";
            AvatarColor = "Mavi";
            MaxUnlockedLevel = 1;
            CreatedAt = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{FullName} ({Username})";
        }
    }
}
