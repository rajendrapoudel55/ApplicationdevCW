using SQLite;

namespace coursework.Models;

public class EntryTag
{
    [PrimaryKey, AutoIncrement]
    public int EntryTagId { get; set; }

    public int EntryId { get; set; }
    public int TagId { get; set; }
}
