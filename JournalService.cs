using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.IO;

// Service for managing the journal logic
public class JournalService
{
    // These fields should store the loaded journal + storage handler
    private JournalData Data;
    private JournalStorage Storage;

    // Constructor MUST be public and must receive Data + Storage as parameters
    public JournalService(JournalData data, JournalStorage storage)
    {
        Data = data;
        Storage = storage;
    }

    // Add a new entry
    public void AddEntry(string content)
    {
        if (string.IsNullOrWhiteSpace(content))
            return;

        // Create the entry
        var entry = new JournalEntry(content);

        // Add it to the list (correct name: Entries)
        Data.Entries.Add(entry);

        // Save the updated journal
        SaveJournal();
    }

    // Return all entries
    public List<JournalEntry> ListEntries()
    {
        return Data.Entries;
    }

    // Return entries matching a date
    public List<JournalEntry> ListEntriesByDate(DateTime date)
    {
        return Data.Entries
            .Where(e => e.CreatedAt.Date == date.Date)
            .ToList();
    }

    // Search entries containing keyword
    public List<JournalEntry> Search(string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return new List<JournalEntry>();

        return Data.Entries
            .Where(e => e.Content.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            .ToList();
    }

    // Get statistics about the journal
    public (int totalEntries, int totalWords, double averageWords) GetStats()
    {
        int totalEntries = Data.Entries.Count;
        int totalWords = Data.Entries.Sum(e => e.WordCount);

        double averageWords = totalEntries == 0 ? 0 : (double)totalWords / totalEntries;

        return (totalEntries, totalWords, averageWords);
    }

    // Export journal as JSON
    public void Export(string filePath)
    {
        string json = JsonSerializer.Serialize(
            Data,
            new JsonSerializerOptions { WriteIndented = true }
        );

        File.WriteAllText(filePath, json);
    }

    // Save to journal.json using the storage system
    private void SaveJournal()
    {
        Storage.Save(Data);
    }
}
