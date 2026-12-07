using System;
using System.Globalization;
using System.IO;

public class Program
{
    public static string BuildReport(string[] lines)
    {
        bool isEventRunning = false;
        DateTime date = DateTime.MinValue;
        string winner = "не найден";
        string item = "не найден";
        string consolation = "не найдена";
        int warnings = 0;
        int errors = 0;

        foreach (string line in lines)
        {
            if (line.Contains("Событие началось: Восстание Ледяного Пламени"))
            {
                isEventRunning = true;
                date = DateTime.ParseExact(line.Substring(0, 10), "yyyy-MM-dd", CultureInfo.InvariantCulture);
            }

            if (!isEventRunning) continue;

            if (line.Contains("[Warning]")) warnings++;
            if (line.Contains("[Error]")) errors++;

            if (line.Contains("[Reward]") && line.Contains(" объявлены победителями"))
            {
                int start = line.IndexOf("[Reward]") + "[Reward] ".Length;
                int end = line.IndexOf(" объявлены победителями");
                winner = line.Substring(start, end - start);
            }

            if (line.Contains("[Loot]") && line.Contains("получили ивентовый предмет:"))
            {
                int start = line.IndexOf("получили ивентовый предмет:") + "получили ивентовый предмет:".Length;
                item = line.Substring(start).Trim();
            }

            if (line.Contains("[Reward]") && line.Contains(" получили утешительную награду:"))
            {
                int clanStart = line.IndexOf("[Reward]") + "[Reward] ".Length;
                int clanEnd = line.IndexOf(" получили утешительную награду:");
                string clan = line.Substring(clanStart, clanEnd - clanStart);

                int pointsStart = line.IndexOf("награду:") + "награду:".Length;
                int points = int.Parse(line.Substring(pointsStart).Trim().Split(' ')[0]);

                consolation = ToGenitive(clan) + ": " + points + " очков";
            }

            if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто")) break;
        }

        int score = GetWinnerScore(lines, winner);

        string dateText = "не найдена";
        if (date != DateTime.MinValue)
            dateText = date.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture);

        string scoreText = "не найдены";
        if (score >= 0)
            scoreText = score.ToString();

        return "# Итоги события: Восстание Ледяного Пламени\n\n"
            + "Дата: " + dateText + "\n"
            + "Победитель: " + winner + "\n"
            + "Очки победителя: " + scoreText + "\n"
            + "Ивентовый предмет: " + item + "\n"
            + "Утешительная награда " + consolation + "\n"
            + "Предупреждений во время события: " + warnings + "\n"
            + "Ошибок во время события: " + errors;
    }

    // Очки победителя. Победитель объявляется позже, чем выдаются очки,
    // поэтому нужен второй проход, но тоже строго внутри границ события.
    static int GetWinnerScore(string[] lines, string winner)
    {
        bool isEventRunning = false;
        string phrase = winner + " получили ";

        foreach (string line in lines)
        {
            if (line.Contains("Событие началось: Восстание Ледяного Пламени"))
                isEventRunning = true;

            if (!isEventRunning) continue;

            if (line.Contains("[Reward]") && line.Contains(phrase) && line.Contains(" очков события"))
            {
                int start = line.IndexOf(phrase) + phrase.Length;
                return int.Parse(line.Substring(start).Split(' ')[0]);
            }

            if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто")) break;
        }
        return -1;
    }

    // "Железные волки" -> "Железных волков"
    static string ToGenitive(string clan)
    {
        string[] words = clan.Split(' ');
        for (int i = 0; i < words.Length; i++)
        {
            if (words[i].EndsWith("ые"))
                words[i] = words[i].Substring(0, words[i].Length - 2) + "ых";
            else if (words[i].EndsWith("ки"))
                words[i] = words[i].Substring(0, words[i].Length - 1) + "ов";
        }
        return string.Join(" ", words);
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        string[] lines = File.ReadAllLines("event_server.log");
        Console.WriteLine(BuildReport(lines));
    }
}