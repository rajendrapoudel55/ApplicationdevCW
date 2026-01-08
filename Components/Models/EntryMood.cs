using SQLite;

namespace coursework.Models;

public class EntryMood
{
    [PrimaryKey, AutoIncrement]
    public int EntryMoodId { get; set; }

    public int EntryId { get; set; }
    public int MoodId { get; set; }

    public string? MoodType { get; set; } // Primary / Secondary
}
