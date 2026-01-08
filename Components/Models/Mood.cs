using SQLite;

namespace coursework.Models;

public class Mood
{
    [PrimaryKey, AutoIncrement]
    public int MoodId { get; set; }

    public string? MoodName { get; set; }
    public string? MoodCategory { get; set; } // Positive / Neutral / Negative
}
