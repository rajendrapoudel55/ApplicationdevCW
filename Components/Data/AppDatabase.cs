using SQLite;
using coursework.Models;

namespace coursework.Data;

public class AppDatabase
{
    private readonly SQLiteAsyncConnection _db;

    public AppDatabase(string dbPath)
    {
        _db = new SQLiteAsyncConnection(dbPath);
        _db.CreateTableAsync<JournalEntry>().Wait();
    }

    // CREATE
    public async Task AddEntryAsync(JournalEntry entry)
    {
        var existing = await _db.Table<JournalEntry>()
            .Where(e => e.EntryDate == entry.EntryDate)
            .FirstOrDefaultAsync();

        if (existing != null)
            throw new Exception("Only one entry per day allowed");

        await _db.InsertAsync(entry);
    }

    // READ
    public Task<List<JournalEntry>> GetEntriesAsync() =>
        _db.Table<JournalEntry>()
           .OrderByDescending(e => e.EntryDate)
           .ToListAsync();

    // UPDATE
    public Task UpdateEntryAsync(JournalEntry entry)
    {
        entry.UpdatedAt = DateTime.Now;
        return _db.UpdateAsync(entry);
    }

    // DELETE
    public Task DeleteEntryAsync(JournalEntry entry) =>
        _db.DeleteAsync(entry);

    // SEARCH
    public Task<List<JournalEntry>> SearchAsync(string keyword) =>
        _db.Table<JournalEntry>()
           .Where(e => e.Title!.Contains(keyword) || e.Content!.Contains(keyword))
           .ToListAsync();
}
