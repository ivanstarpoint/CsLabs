using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;

public class Program
{
    public static void Main()
    {
        string logPath = "event_server.log";
        if (!File.Exists(logPath))
        {
            Console.WriteLine("Файл event_server.log не найден.");
            return;
        }

        string[] lines = File.ReadAllLines(logPath);
        LogEntry[] entries = ParseLog(lines);

        Console.WriteLine("Всего записей: " + entries.Length);
        Console.WriteLine("Предупреждений (Warning): " + CountByLevel(entries, "Warning"));
        Console.WriteLine("Ошибок (Error): " + CountByLevel(entries, "Error"));
        Console.WriteLine("Критичных (Fatal): " + CountByLevel(entries, "Fatal"));
        Console.WriteLine("Статус сервера: " + GetServerStatus(entries));
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            return Array.Empty<LogEntry>();
        }

        var result = new List<LogEntry>();

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            LogEntry? entry = TryParseLine(line);
            if (entry != null)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        return FilterEntries(entries, entry => entry.Timestamp.Date == date.Date);
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        if (string.IsNullOrEmpty(level))
        {
            return Array.Empty<LogEntry>();
        }

        return FilterEntries(entries, entry => string.Equals(entry.Level, level, StringComparison.Ordinal));
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        if (string.IsNullOrEmpty(category))
        {
            return Array.Empty<LogEntry>();
        }

        return FilterEntries(entries, entry => string.Equals(entry.Category, category, StringComparison.Ordinal));
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return Array.Empty<LogEntry>();
        }

        return FilterEntries(entries, entry =>
            entry.Message != null &&
            entry.Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        if (entries == null || entries.Length == 0 || string.IsNullOrEmpty(level))
        {
            return 0;
        }

        int count = 0;
        for (int i = 0; i < entries.Length; i++)
        {
            if (string.Equals(entries[i].Level, level, StringComparison.Ordinal))
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        if (entries == null || entries.Length == 0)
        {
            return "Сервер работает штатно";
        }

        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];

            if (string.Equals(entry.Level, "Fatal", StringComparison.Ordinal) &&
                string.Equals(entry.Category, "Server", StringComparison.Ordinal))
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (string.Equals(entry.Level, "Error", StringComparison.Ordinal))
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    public static void ExportFiltered(string path, LogEntry[] entries)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            throw new ArgumentException("Путь к файлу не может быть пустым.", nameof(path));
        }

        if (entries == null)
        {
            File.WriteAllLines(path, Array.Empty<string>());
            return;
        }

        string[] outputLines = new string[entries.Length];
        for (int i = 0; i < entries.Length; i++)
        {
            LogEntry entry = entries[i];
            string formattedTime = entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture);
            outputLines[i] = formattedTime + " [" + entry.Level + "][" + entry.Category + "] " + entry.Message;
        }

        File.WriteAllLines(path, outputLines);
    }

    private static LogEntry[] FilterEntries(LogEntry[] entries, Func<LogEntry, bool> predicate)
    {
        if (entries == null || entries.Length == 0 || predicate == null)
        {
            return Array.Empty<LogEntry>();
        }

        var result = new List<LogEntry>();
        for (int i = 0; i < entries.Length; i++)
        {
            if (predicate(entries[i]))
            {
                result.Add(entries[i]);
            }
        }

        return result.ToArray();
    }

    private static LogEntry? TryParseLine(string line)
    {
        if (line.Length < 23)
        {
            return null;
        }

        string timestampPart = line.Substring(0, 23);
        if (!DateTime.TryParseExact(
            timestampPart,
            "yyyy-MM-dd HH:mm:ss.fff",
            CultureInfo.InvariantCulture,
            DateTimeStyles.None,
            out DateTime timestamp))
        {
            return null;
        }

        int firstOpenBracket = line.IndexOf('[', 23);
        int firstCloseBracket = firstOpenBracket >= 0 ? line.IndexOf(']', firstOpenBracket + 1) : -1;
        int secondOpenBracket = firstCloseBracket >= 0 ? line.IndexOf('[', firstCloseBracket + 1) : -1;
        int secondCloseBracket = secondOpenBracket >= 0 ? line.IndexOf(']', secondOpenBracket + 1) : -1;

        if (firstOpenBracket < 0 || firstCloseBracket < 0 || secondOpenBracket < 0 || secondCloseBracket < 0)
        {
            return null;
        }

        string level = line.Substring(firstOpenBracket + 1, firstCloseBracket - firstOpenBracket - 1);
        string category = line.Substring(secondOpenBracket + 1, secondCloseBracket - secondOpenBracket - 1);

        int messageStart = secondCloseBracket + 1;
        if (messageStart < line.Length && line[messageStart] == ' ')
        {
            messageStart++;
        }

        string message = messageStart <= line.Length ? line.Substring(messageStart) : string.Empty;

        return new LogEntry
        {
            Timestamp = timestamp,
            Level = level,
            Category = category,
            Message = message
        };
    }
}