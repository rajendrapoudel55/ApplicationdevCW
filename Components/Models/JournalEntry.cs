using SQLite;

namespace coursework.Models;

public class JournalEntry
{
    [PrimaryKey, AutoIncrement]
    public int EntryId { get; set; }

    [Indexed(Unique = true)]
    public DateTime EntryDate { get; set; }

    public string? Title { get; set; }
    public string? Content { get; set; }

    // ✅ MOOD TRACKING
    public string? PrimaryMood { get; set; }
    public string? SecondaryMood { get; set; }

    // ✅ TAGGING (comma-separated)
    public string? Tags { get; set; }

    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}
