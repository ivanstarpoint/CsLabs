using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

public class Program
{
    private const string StatusOk = "Сервер работает штатно";
    private const string StatusErrors = "Есть ошибки: требуется проверка";
    private const string StatusCritical = "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";

    public static void Main()
    {
        // Чтобы русские буквы нормально отображались в консоли.
        Console.OutputEncoding = Encoding.UTF8;

        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] entries = ParseLog(lines);

        Console.WriteLine("Всего записей в журнале: " + entries.Length);
        Console.WriteLine();

        // Фильтрация по дате
        LogEntry[] maintenanceDay = FilterByDate(entries, new DateTime(2026, 9, 2));
        Console.WriteLine("Записи за 2026-09-02: " + maintenanceDay.Length);
        PrintEntries(maintenanceDay);
        Console.WriteLine();

        // Количество записей по каждому уровню
        Console.WriteLine("Количество записей по уровням:");
        Console.WriteLine("  Info:    " + CountByLevel(entries, "Info"));
        Console.WriteLine("  Warning: " + CountByLevel(entries, "Warning"));
        Console.WriteLine("  Error:   " + CountByLevel(entries, "Error"));
        Console.WriteLine("  Fatal:   " + CountByLevel(entries, "Fatal"));
        Console.WriteLine();

        // Фильтрация по уровню
        LogEntry[] errors = FilterByLevel(entries, "Error");
        Console.WriteLine("Записи уровня Error: " + errors.Length);
        PrintEntries(errors);
        Console.WriteLine();

        // Фильтрация по категории (выводим только количество)
        Console.WriteLine("Записей категории Server:   " + FilterByCategory(entries, "Server").Length);
        Console.WriteLine("Записей категории Combat:   " + FilterByCategory(entries, "Combat").Length);
        Console.WriteLine("Записей категории Database: " + FilterByCategory(entries, "Database").Length);
        Console.WriteLine();

        // Поиск текста без учёта регистра
        LogEntry[] found = Search(entries, "сердце эмберфанга");
        Console.WriteLine("Записи, содержащие \"сердце эмберфанга\": " + found.Length);
        PrintEntries(found);
        Console.WriteLine();

        // Итоговый статус сервера
        Console.WriteLine("Статус сервера: " + GetServerStatus(entries));
    }

    // Превращает строки журнала в массив объектов LogEntry.
    // Формат строки: yyyy-MM-dd HH:mm:ss.fff [level][category] message
    public static LogEntry[] ParseLog(string[] lines)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (string line in lines)
        {
            // Пустые строки пропускаем, чтобы они не ломали разбор.
            if (line.Trim() == "")
            {
                continue;
            }

            // Позиции квадратных скобок: [level][category]
            int levelStart = line.IndexOf('[');
            int levelEnd = line.IndexOf(']', levelStart);
            int categoryStart = line.IndexOf('[', levelEnd);
            int categoryEnd = line.IndexOf(']', categoryStart);

            string timestampText = line.Substring(0, levelStart).Trim();

            LogEntry entry = new LogEntry();
            entry.Timestamp = DateTime.ParseExact(
                timestampText,
                "yyyy-MM-dd HH:mm:ss.fff",
                CultureInfo.InvariantCulture);
            entry.Level = line.Substring(levelStart + 1, levelEnd - levelStart - 1);
            entry.Category = line.Substring(categoryStart + 1, categoryEnd - categoryStart - 1);
            entry.Message = line.Substring(categoryEnd + 1).Trim();

            result.Add(entry);
        }

        return result.ToArray();
    }

    // Записи за указанный календарный день (время игнорируется).
    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Timestamp.Date == date.Date)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    // Записи указанного уровня: Info, Warning, Error или Fatal.
    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Level == level)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    // Записи указанной категории: Server, Combat, Database и т. д.
    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Category == category)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    // Записи, в тексте сообщения которых есть заданная строка (регистр не важен).
    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> result = new List<LogEntry>();

        foreach (LogEntry entry in entries)
        {
            if (entry.Message.IndexOf(text, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                result.Add(entry);
            }
        }

        return result.ToArray();
    }

    // Сколько записей имеют указанный уровень.
    public static int CountByLevel(LogEntry[] entries, string level)
    {
        return FilterByLevel(entries, level).Length;
    }

    // Определяет общий статус сервера по журналу.
    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasProblems = false;

        foreach (LogEntry entry in entries)
        {
            // Самое важное: Fatal в категории Server.
            if (entry.Level == "Fatal" && entry.Category == "Server")
            {
                return StatusCritical;
            }

            // Error, а также Fatal из другой категории, считаем ошибкой.
            if (entry.Level == "Error" || entry.Level == "Fatal")
            {
                hasProblems = true;
            }
        }

        if (hasProblems)
        {
            return StatusErrors;
        }

        return StatusOk;
    }

    // Вспомогательный метод для вывода записей в консоль.
    private static void PrintEntries(LogEntry[] entries)
    {
        foreach (LogEntry entry in entries)
        {
            Console.WriteLine("  " + entry.Timestamp.ToString("yyyy-MM-dd HH:mm:ss.fff", CultureInfo.InvariantCulture)
                + " [" + entry.Level + "][" + entry.Category + "] " + entry.Message);
        }
    }
}
