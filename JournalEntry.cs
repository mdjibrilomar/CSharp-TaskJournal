using System;

public class JournalEntry
{
    public Guid Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Content { get; set; }
    public int WordCount { get; set; }

    public JournalEntry(string content)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.Now;
        Content = content;
        WordCount = CalculateWordCount(content);
    }

    private int CalculateWordCount(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }
}

