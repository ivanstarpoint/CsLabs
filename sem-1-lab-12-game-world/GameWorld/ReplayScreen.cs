using System;

namespace GameReplay;

public static class ReplayScreen
{
    public static void Run(IReplaySession session)
    {
        Console.Clear();

        while (true)
        {
            ReplayFrame frame = session.GetFrame();

            Console.Clear();

            Console.WriteLine("=== GAME WORLD ===");
            Console.WriteLine($"Здоровье: {frame.Health}");
            Console.WriteLine(
                $"Ход: {frame.CompletedSteps}/{frame.TotalSteps}");
            Console.WriteLine();

            foreach (string row in frame.MapRows)
            {
                Console.WriteLine(row);
            }

            Console.WriteLine();
            Console.WriteLine("Журнал:");
            Console.WriteLine(frame.LogText);

            if (frame.CompletedSteps >= frame.TotalSteps)
            {
                Console.WriteLine("Воспроизведение завершено.");
                Console.WriteLine("Нажмите любую клавишу для выхода.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine("Пробел — следующий ход, Esc — выход.");

            ConsoleKey key = Console.ReadKey(true).Key;

            if (key == ConsoleKey.Escape)
            {
                return;
            }

            if (key == ConsoleKey.Spacebar)
            {
                session.Step();
            }
        }
    }
}