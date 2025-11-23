using System;
using System.IO;
using System.Text.Json;

public class JournalStorage
{
    public string FilePath { get; set; } = "journal.json";

    // Check if the file exists
    public bool FileExists()
    {
        return File.Exists(FilePath);
    }

    // Load journal data from file
    public JournalData Load()
    {
        // If file does not exist yet -> return empty journal
        if (!FileExists())
        {
            return new JournalData();
        }

        try
        {
            string json = File.ReadAllText(FilePath);
            JournalData? data = JsonSerializer.Deserialize<JournalData>(json);

            // If deserialization fails and returns null -> new empty journal
            return data ?? new JournalData();
        }
        catch
        {
            // Simple error handling:
            // if the file is corrupted or invalid JSON -> return new empty journal
            return new JournalData();
        }
    }

    // Save journal data to file
    public void Save(JournalData data)
    {
        string json = JsonSerializer.Serialize(
            data,
            new JsonSerializerOptions { WriteIndented = true }); // pretty JSON

        File.WriteAllText(FilePath, json);
    }
}
