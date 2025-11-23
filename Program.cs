using System;
using System.Globalization;
using System.Text;

public class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.Title = "CSharp-TaskJournal";

        // Initialize storage and load existing data (or create empty)
        var storage = new JournalStorage();
        JournalData data = storage.Load();

        // Create the service that will handle all journal logic
        var service = new JournalService(data, storage);

        // Main loop
        while (true)
        {
            ShowMenu();
            Console.Write("Choice: ");
            string? choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    AddEntryFlow(service);
                    break;

                case "2":
                    ListAllEntriesFlow(service);
                    break;

                case "3":
                    ListEntriesByDateFlow(service);
                    break;

                case "4":
                    SearchEntriesFlow(service);
                    break;

                case "5":
                    ShowStatsFlow(service);
                    break;

                case "6":
                    ExportFlow(service);
                    break;

                case "7":
                    Console.WriteLine("Goodbye!");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please try again.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("=== TASK JOURNAL ===");
        Console.WriteLine("1) Add entry");
        Console.WriteLine("2) View all entries");
        Console.WriteLine("3) View entries by date");
        Console.WriteLine("4) Search entries");
        Console.WriteLine("5) View statistics");
        Console.WriteLine("6) Export to file");
        Console.WriteLine("7) Exit");
        Console.WriteLine();
    }

    // ---- MENU FLOWS ----

    private static void AddEntryFlow(JournalService service)
    {
        Console.WriteLine("Enter your entry text. Finish with an empty line:");
        var sb = new StringBuilder();

        while (true)
        {
            string? line = Console.ReadLine();
            if (string.IsNullOrEmpty(line))
                break;

            sb.AppendLine(line);
        }

        string content = sb.ToString().Trim();
        if (string.IsNullOrWhiteSpace(content))
        {
            Console.WriteLine("Entry is empty. Nothing added.");
            return;
        }

        service.AddEntry(content);
        Console.WriteLine("Entry added.");
    }

    private static void ListAllEntriesFlow(JournalService service)
    {
        var entries = service.ListEntries();
        if (entries.Count == 0)
        {
            Console.WriteLine("No entries found.");
            return;
        }

        Console.WriteLine("=== ALL ENTRIES ===");
        foreach (var entry in entries)
        {
            Console.WriteLine($"[{entry.CreatedAt:yyyy-MM-dd HH:mm}]  (Words: {entry.WordCount})");
            Console.WriteLine(entry.Content);
            Console.WriteLine(new string('-', 40));
        }
    }

    private static void ListEntriesByDateFlow(JournalService service)
    {
        Console.Write("Enter date (yyyy-MM-dd): ");
        string? input = Console.ReadLine();

        if (!DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime date))
        {
            Console.WriteLine("Invalid date format.");
            return;
        }

        var entries = service.ListEntriesByDate(date);
        if (entries.Count == 0)
        {
            Console.WriteLine("No entries for this date.");
            return;
        }

        Console.WriteLine($"=== ENTRIES FOR {date:yyyy-MM-dd} ===");
        foreach (var entry in entries)
        {
            Console.WriteLine($"[{entry.CreatedAt:HH:mm}]  (Words: {entry.WordCount})");
            Console.WriteLine(entry.Content);
            Console.WriteLine(new string('-', 40));
        }
    }

    private static void SearchEntriesFlow(JournalService service)
    {
        Console.Write("Enter a keyword to search: ");
        string? keyword = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(keyword))
        {
            Console.WriteLine("Empty keyword. Nothing to search.");
            return;
        }

        var results = service.Search(keyword);
        if (results.Count == 0)
        {
            Console.WriteLine("No entries matched your search.");
            return;
        }

        Console.WriteLine($"=== SEARCH RESULTS FOR \"{keyword}\" ===");
        foreach (var entry in results)
        {
            Console.WriteLine($"[{entry.CreatedAt:yyyy-MM-dd HH:mm}]  (Words: {entry.WordCount})");
            Console.WriteLine(entry.Content);
            Console.WriteLine(new string('-', 40));
        }
    }

    private static void ShowStatsFlow(JournalService service)
    {
        var (totalEntries, totalWords, averageWords) = service.GetStats();

        Console.WriteLine("=== JOURNAL STATISTICS ===");
        Console.WriteLine($"Total entries         : {totalEntries}");
        Console.WriteLine($"Total words           : {totalWords}");
        Console.WriteLine($"Average words/entry   : {averageWords:F2}");
    }

    private static void ExportFlow(JournalService service)
    {
        Console.Write("Enter export file path (leave empty for 'journal_export.txt'): ");
        string? path = Console.ReadLine();

        if (string.IsNullOrWhiteSpace(path))
        {
            path = "journal_export.txt";
        }

        try
        {
            service.Export(path);
            Console.WriteLine($"Journal exported to: {path}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error while exporting:");
            Console.WriteLine(ex.Message);
        }
    }
}

