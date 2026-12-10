using System.Collections.Generic;
using System.Text;

public class Program
{
    private const int MinMemoryGb = 2;
    private const int RecommendedMemoryForLargeServerGb = 8;
    private const int HighPlayerCountThreshold = 100;

    public static void Main()
    {
        int maxPlayers = ReadInt("Введите максимальное количество игроков:");
        int memoryGb = ReadInt("Введите объём оперативной памяти (ГБ):");
        bool isPublic = ReadBool("Сервер публичный? (y/n):");
        bool hasPassword = ReadBool("Сервер защищён паролем? (y/n):");

        string summary = CheckConfiguration(maxPlayers, memoryGb, isPublic, hasPassword);
        Console.WriteLine(summary);

        string allIssues = FormatAllIssues(maxPlayers, memoryGb, isPublic, hasPassword);
        Console.WriteLine();
        Console.WriteLine("Все найденные замечания:");
        Console.WriteLine(allIssues);
    }

    public static string CheckConfiguration(int maxPlayers, int memoryGb, bool isPublic, bool hasPassword)
    {
        string? blockingIssue = FindBlockingIssue(maxPlayers, memoryGb);
        if (blockingIssue != null)
        {
            return blockingIssue;
        }

        string? warning = FindWarning(maxPlayers, memoryGb, isPublic, hasPassword);
        if (warning != null)
        {
            return warning;
        }

        return "Сервер готов к запуску.";
    }

    public static List<string> CollectConfigurationIssues(int maxPlayers, int memoryGb, bool isPublic, bool hasPassword)
    {
        List<string> issues = new List<string>();

        if (maxPlayers <= 0)
        {
            issues.Add("Запуск невозможен: количество игроков должно быть больше нуля.");
        }

        if (memoryGb < MinMemoryGb)
        {
            issues.Add("Запуск невозможен: серверу недостаточно оперативной памяти.");
        }

        if (isPublic && hasPassword)
        {
            issues.Add("Запуск возможен с предупреждением: публичный сервер защищён паролем.");
        }

        if (maxPlayers > HighPlayerCountThreshold && memoryGb < RecommendedMemoryForLargeServerGb)
        {
            issues.Add("Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.");
        }

        return issues;
    }

    public static string FormatAllIssues(int maxPlayers, int memoryGb, bool isPublic, bool hasPassword)
    {
        List<string> issues = CollectConfigurationIssues(maxPlayers, memoryGb, isPublic, hasPassword);
        if (issues.Count == 0)
        {
            return "Сервер готов к запуску.";
        }

        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < issues.Count; i++)
        {
            if (i > 0)
            {
                builder.AppendLine();
            }

            builder.Append(issues[i]);
        }

        return builder.ToString();
    }

    private static string? FindBlockingIssue(int maxPlayers, int memoryGb)
    {
        if (maxPlayers <= 0)
        {
            return "Запуск невозможен: количество игроков должно быть больше нуля.";
        }

        if (memoryGb < MinMemoryGb)
        {
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";
        }

        return null;
    }

    private static string? FindWarning(int maxPlayers, int memoryGb, bool isPublic, bool hasPassword)
    {
        if (isPublic && hasPassword)
        {
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        }

        if (maxPlayers > HighPlayerCountThreshold && memoryGb < RecommendedMemoryForLargeServerGb)
        {
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";
        }

        return null;
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();
            if (int.TryParse(input, out int value))
            {
                return value;
            }

            Console.WriteLine("Некорректный ввод. Введите целое число.");
        }
    }

    private static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            string? input = Console.ReadLine();
            if (input == null)
            {
                continue;
            }

            string normalized = input.Trim().ToLowerInvariant();
            if (normalized == "y" || normalized == "yes" || normalized == "true" || normalized == "1" || normalized == "да")
            {
                return true;
            }

            if (normalized == "n" || normalized == "no" || normalized == "false" || normalized == "0" || normalized == "нет")
            {
                return false;
            }

            Console.WriteLine("Некорректный ввод. Введите 'y'/'да' или 'n'/'нет'.");
        }
    }
}