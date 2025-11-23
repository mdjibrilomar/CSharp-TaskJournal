# 📘 CSharp-TaskJournal

A simple and clean **console-based task journal** written in C#.  
It allows you to add daily entries, view notes, search entries, generate statistics, and export everything to a text file.

This project demonstrates **C# OOP**, **JSON storage**, **file handling**, and **clean console UI design**.

---

## 🚀 Features

- 📝 Add journal entries (automatic word count)
- 📅 View entries by date
- 🔍 Search entries (case-insensitive)
- 📋 View all entries
- 📊 Statistics:
  - Total entries  
  - Total word count  
  - Average words per entry  
- 📤 Export all entries to a `.txt` file
- 💾 Automatic JSON persistence
- 🔧 Clean project architecture

---

## 📂 Project Structure
CSharp-TaskJournal/
│
├── Data/
│ └── JournalStorage.cs
│
├── Models/
│ ├── JournalEntry.cs
│ └── JournalData.cs
│
├── Services/
│ └── JournalService.cs
│
└── Program.cs

---

## 🛠️ Technologies Used

- **C# / .NET 8**
- **System.Text.Json** for serialization
- **LINQ** for searching & filtering
- **File I/O**
- **Console UI**

---

## 📥 Installation

1. Clone the repository:

```bash
git clone https://github.com/YOUR-USERNAME/CSharp-TaskJournal.git


📘 Usage
=== TASK JOURNAL ===
1) Add entry
2) View all entries
3) View entries by date
4) Search entries
5) View statistics
6) Export to file
7) Exit


✔ Add Entry

Type multiple lines of text.
Press Enter on an empty line to finish.


✔ Statistics Example
Total entries: 5
Total words: 238
Average words per entry: 47.6

📤 Export Example
--- TASK JOURNAL EXPORT ---
Generated at: 2025-01-23

[2025-01-23 14:12]
Words: 12
Today I went to the gym and started learning C# again.
----------------------------------------

🧩 Future Improvements

Tag system (#school, #gym, #work)

Sorting options (by length, date, keywords)

Password-protected journal

Better console UI (colors)

WPF GUI version


📄 License

This project is open-source under the MIT License.

⭐ Support

If you like this project, give it a star ⭐ on GitHub!

