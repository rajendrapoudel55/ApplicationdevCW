using coursework.Data;
using coursework.Models;

namespace coursework.ViewModels;

public class JournalEntryViewModel
{
    private readonly AppDatabase _database;

    public List<JournalEntry> Entries { get; set; } = new();
    public JournalEntry? SelectedEntry { get; set; }

    public string? Title { get; set; }
    public string? Content { get; set; }

    // ✅ MOOD
    public string PrimaryMood { get; set; } = "";
    public string SecondaryMood { get; set; } = "";

    // ✅ TAGS
    public List<string> SelectedTags { get; set; } = new();

    public string SearchText { get; set; } = "";

    public bool IsEditMode => SelectedEntry != null;

    public JournalEntryViewModel(AppDatabase database)
    {
        _database = database;
    }

    public async Task LoadAsync()
    {
        Entries = await _database.GetEntriesAsync();
    }

    public async Task SaveAsync()
    {
        if (IsEditMode && SelectedEntry != null)
        {
            SelectedEntry.Title = Title;
            SelectedEntry.Content = Content;
            SelectedEntry.PrimaryMood = PrimaryMood;
            SelectedEntry.SecondaryMood = SecondaryMood;
            SelectedEntry.Tags = string.Join(",", SelectedTags);

            await _database.UpdateEntryAsync(SelectedEntry);
            SelectedEntry = null;
        }
        else
        {
            await _database.AddEntryAsync(new JournalEntry
            {
                EntryDate = DateTime.Today,
                Title = Title,
                Content = Content,
                PrimaryMood = PrimaryMood,
                SecondaryMood = SecondaryMood,
                Tags = string.Join(",", SelectedTags),
                CreatedAt = DateTime.Now,
                UpdatedAt = DateTime.Now
            });
        }

        Clear();
        await LoadAsync();
    }

    public void Edit(JournalEntry entry)
    {
        SelectedEntry = entry;
        Title = entry.Title;
        Content = entry.Content;
        PrimaryMood = entry.PrimaryMood ?? "";
        SecondaryMood = entry.SecondaryMood ?? "";
        SelectedTags = (entry.Tags ?? "").Split(',', StringSplitOptions.RemoveEmptyEntries).ToList();
    }

    public async Task DeleteAsync(JournalEntry entry)
    {
        await _database.DeleteEntryAsync(entry);
        await LoadAsync();
    }

    public async Task SearchAsync()
    {
        Entries = string.IsNullOrWhiteSpace(SearchText)
            ? await _database.GetEntriesAsync()
            : await _database.SearchAsync(SearchText);
    }

    private void Clear()
    {
        Title = "";
        Content = "";
        PrimaryMood = "";
        SecondaryMood = "";
        SelectedTags.Clear();
    }
}
