using SQLite;

namespace coursework.Models;

public class Tag
{
    [PrimaryKey, AutoIncrement]
    public int TagId { get; set; }

    public string? TagName { get; set; }
    public bool IsCustom { get; set; }
}
