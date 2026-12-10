using System;
using System.Globalization;
using System.IO;

public class Program
{
    private const string EventStartMarker = "Событие началось: Восстание Ледяного Пламени";
    private const string EventEndMarker = "Событие \"Восстание Ледяного Пламени\" закрыто";
    private const string WinnerPhrase = " объявлены победителями события";
    private const string RewardPhraseEnd = " очков события";
    private const string LootMarker = "получили ивентовый предмет:";
    private const string ConsolationMarker = "утешительную награду:";
    private const string PlayerKillMarker = " победил ";
    private const string PlayerKillSuffix = " врагов";
    private const string PlayerPrefix = "Игрок ";

    public static void Main()
    {
        string logPath = "event_server.log";
        if (!File.Exists(logPath))
        {
            Console.WriteLine("Файл event_server.log не найден.");
            return;
        }

        string[] lines = File.ReadAllLines(logPath);
        string report = BuildReport(lines);
        Console.WriteLine(report);
    }

    public static string BuildReport(string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            return "# Итоги события: Восстание Ледяного Пламени";
        }

        DateTime eventDate = ExtractEventDate(lines);
        string winner = ExtractWinner(lines);
        int winnerPoints = ExtractWinnerPoints(lines, winner);
        string eventItem = ExtractEventItem(lines);
        string consolationReward = ExtractConsolationReward(lines);
        int warningCount = CountByLevel(lines, "[Warning]");
        int errorCount = CountByLevel(lines, "[Error]");
        string bestPlayerLine = BuildBestPlayerLine(lines);

        string formattedDate = eventDate != DateTime.MinValue
            ? eventDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)
            : "неизвестно";

        return "# Итоги события: Восстание Ледяного Пламени\n\n" +
               "Дата: " + formattedDate + "\n" +
               "Победитель: " + winner + "\n" +
               "Очки победителя: " + winnerPoints + "\n" +
               "Ивентовый предмет: " + eventItem + "\n" +
               "Утешительная награда Железных волков: " + consolationReward + "\n" +
               "Предупреждений во время события: " + warningCount + "\n" +
               "Ошибок во время события: " + errorCount +
               bestPlayerLine;
    }

    private static string ExtractMessage(string line)
    {
        int messageStart = line.IndexOf("] ", StringComparison.Ordinal);
        if (messageStart < 0)
        {
            return string.Empty;
        }

        return line.Substring(messageStart + 2).Trim();
    }

    private static DateTime ExtractEventDate(string[] lines)
    {
        bool inEvent = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
                if (line.Length >= 10 && DateTime.TryParseExact(
                    line.Substring(0, 10),
                    "yyyy-MM-dd",
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime parsedDate))
                {
                    return parsedDate;
                }
            }

            if (inEvent && line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return DateTime.MinValue;
    }

    private static string ExtractWinner(string[] lines)
    {
        bool inEvent = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            if (line.Contains("[Reward]", StringComparison.Ordinal) && line.Contains(WinnerPhrase, StringComparison.Ordinal))
            {
                string message = ExtractMessage(line);
                int endIndex = message.IndexOf(WinnerPhrase, StringComparison.Ordinal);
                if (endIndex > 0)
                {
                    return message.Substring(0, endIndex).Trim();
                }
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return string.Empty;
    }

    private static int ExtractWinnerPoints(string[] lines, string winner)
    {
        if (string.IsNullOrEmpty(winner))
        {
            return 0;
        }

        string prefix = winner + " получили ";
        bool inEvent = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            if (line.Contains("[Reward]", StringComparison.Ordinal) && line.Contains(prefix, StringComparison.Ordinal))
            {
                string message = ExtractMessage(line);
                int start = message.IndexOf(prefix, StringComparison.Ordinal);
                if (start >= 0)
                {
                    int numStart = start + prefix.Length;
                    int numEnd = message.IndexOf(RewardPhraseEnd, numStart, StringComparison.Ordinal);
                    if (numEnd > numStart && int.TryParse(message.Substring(numStart, numEnd - numStart).Trim(), out int points))
                    {
                        return points;
                    }
                }
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return 0;
    }

    private static string ExtractEventItem(string[] lines)
    {
        bool inEvent = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            if (line.Contains("[Loot]", StringComparison.Ordinal) && line.Contains(LootMarker, StringComparison.Ordinal))
            {
                string message = ExtractMessage(line);
                int idx = message.IndexOf(LootMarker, StringComparison.Ordinal);
                if (idx >= 0)
                {
                    return message.Substring(idx + LootMarker.Length).Trim();
                }
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return string.Empty;
    }

    private static string ExtractConsolationReward(string[] lines)
    {
        bool inEvent = false;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            if (line.Contains("[Reward]", StringComparison.Ordinal) && line.Contains(ConsolationMarker, StringComparison.Ordinal))
            {
                string message = ExtractMessage(line);
                int idx = message.IndexOf(ConsolationMarker, StringComparison.Ordinal);
                if (idx >= 0)
                {
                    string rawReward = message.Substring(idx + ConsolationMarker.Length).Trim();
                    if (int.TryParse(rawReward, out _))
                    {
                        return rawReward + " очков";
                    }

                    return rawReward;
                }
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return string.Empty;
    }

    private static int CountByLevel(string[] lines, string levelTag)
    {
        int count = 0;
        bool inEvent = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            if (line.Contains(levelTag, StringComparison.Ordinal))
            {
                count++;
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        return count;
    }

    private static string BuildBestPlayerLine(string[] lines)
    {
        string bestPlayer = string.Empty;
        int maxKills = -1;
        bool inEvent = false;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Contains(EventStartMarker, StringComparison.Ordinal))
            {
                inEvent = true;
            }

            if (!inEvent)
            {
                continue;
            }

            string message = ExtractMessage(line);
            int killPos = message.IndexOf(PlayerKillMarker, StringComparison.Ordinal);
            int suffixPos = killPos >= 0 ? message.IndexOf(PlayerKillSuffix, killPos + PlayerKillMarker.Length, StringComparison.Ordinal) : -1;

            if (killPos > 0 && suffixPos > killPos + PlayerKillMarker.Length)
            {
                string countPart = message.Substring(killPos + PlayerKillMarker.Length, suffixPos - (killPos + PlayerKillMarker.Length)).Trim();
                if (int.TryParse(countPart, out int kills) && kills > maxKills)
                {
                    maxKills = kills;
                    string beforeKill = message.Substring(0, killPos).Trim();
                    if (beforeKill.StartsWith(PlayerPrefix, StringComparison.Ordinal))
                    {
                        bestPlayer = beforeKill.Substring(PlayerPrefix.Length).Trim();
                    }
                    else
                    {
                        bestPlayer = beforeKill;
                    }
                }
            }

            if (line.Contains(EventEndMarker, StringComparison.Ordinal))
            {
                break;
            }
        }

        if (maxKills < 0 || string.IsNullOrEmpty(bestPlayer))
        {
            return string.Empty;
        }

        return "\nЛучший игрок: " + bestPlayer + " (" + maxKills + " побед)";
    }
}