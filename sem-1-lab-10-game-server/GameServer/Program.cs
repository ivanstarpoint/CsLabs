
using System;
using System.Diagnostics;

internal class Program
{
    private static void Main()
    {
        try
        {
            GameServer server = GameServer.Load("players.csv");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("=== ИГРОВОЙ СЕРВЕР ===");
                Console.WriteLine("1 - Подключить игрока");
                Console.WriteLine("2 - Отключить игрока");
                Console.WriteLine("3 - Показать всех игроков");
                Console.WriteLine("4 - Найти игрока");
                Console.WriteLine("5 - Изменить характеристики");
                Console.WriteLine("6 - Показать информацию");
                Console.WriteLine("7 - Сравнить скорость поиска");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddPlayer(server);
                            break;

                        case "2":
                            Console.Write("Введите логин: ");
                            server.DisconnectPlayer(Console.ReadLine() ?? "");
                            Console.WriteLine("Игрок отключён.");
                            break;

                        case "3":
                            ShowAllPlayers(server);
                            break;

                        case "4":
                        case "6":
                            FindAndShowPlayer(server);
                            break;

                        case "5":
                            ChangePlayer(server);
                            break;

                        case "7":
                            CompareSearchSpeed(server);
                            break;

                        case "0":
                            isRunning = false;
                            break;

                        default:
                            Console.WriteLine("Неизвестная команда.");
                            break;
                    }
                }
                catch (Exception exception)
                {
                    Console.WriteLine("Ошибка: " + exception.Message);
                }
            }

            Console.WriteLine("Сервер остановлен.");
        }
        catch (Exception exception)
        {
            Console.WriteLine("Не удалось запустить сервер: " + exception.Message);
        }
    }

    private static void AddPlayer(GameServer server)
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine() ?? "";

        int level = ReadInt("Введите уровень: ");
        int health = ReadInt("Введите здоровье: ");

        Player player = new Player(login, level, health, true);

        server.AddPlayer(player);

        Console.WriteLine("Игрок подключён.");
    }

    private static void ShowAllPlayers(GameServer server)
    {
        Console.WriteLine();
        Console.WriteLine("=== СПИСОК ИГРОКОВ ===");

        foreach (Player player in server.Players)
        {
            Console.WriteLine(player);
        }
    }

    private static void FindAndShowPlayer(GameServer server)
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine() ?? "";

        Player player = server.FindByLogin(login);

        Console.WriteLine(player);
    }

    private static void ChangePlayer(GameServer server)
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine() ?? "";

        int level = ReadInt("Введите новый уровень: ");
        int health = ReadInt("Введите новое здоровье: ");

        server.ChangePlayerCharacteristics(login, level, health);

        Console.WriteLine("Характеристики изменены.");
    }

    private static int ReadInt(string message)
    {
        while (true)
        {
            Console.Write(message);

            if (int.TryParse(Console.ReadLine(), out int value))
            {
                return value;
            }

            Console.WriteLine("Введите целое число.");
        }
    }

    private static void CompareSearchSpeed(GameServer server)
    {
        const int additionalPlayers = 10000;
        const int searchCount = 1000;

        GameServer benchmarkServer = new GameServer();

        foreach (Player player in server.Players)
        {
            benchmarkServer.AddPlayer(
                new Player(
                    player.Login,
                    player.Level,
                    player.Health,
                    player.IsOnline));
        }

        for (int i = 1; i <= additionalPlayers; i++)
        {
            Player player = new Player(
                "BenchmarkPlayer" + i,
                1 + i % 50,
                50 + i % 51,
                false);

            benchmarkServer.AddPlayer(player);
        }

        string login = "BenchmarkPlayer" + additionalPlayers;

        // Первый поиск выполняется перед измерением.
        // Это позволяет подготовить методы к работе.
        benchmarkServer.FindByLoginInList(login);
        benchmarkServer.FindByLogin(login);

        Stopwatch listStopwatch = Stopwatch.StartNew();

        for (int i = 0; i < searchCount; i++)
        {
            benchmarkServer.FindByLoginInList(login);
        }

        listStopwatch.Stop();

        Stopwatch dictionaryStopwatch = Stopwatch.StartNew();

        for (int i = 0; i < searchCount; i++)
        {
            benchmarkServer.FindByLogin(login);
        }

        dictionaryStopwatch.Stop();

        Console.WriteLine();
        Console.WriteLine("=== СРАВНЕНИЕ ПРОИЗВОДИТЕЛЬНОСТИ ===");
        Console.WriteLine($"Количество игроков: {benchmarkServer.Players.Count}");
        Console.WriteLine($"Количество поисков: {searchCount}");

        Console.WriteLine(
            $"Поиск через список: {listStopwatch.Elapsed.TotalMilliseconds:F4} мс");

        Console.WriteLine(
            $"Поиск через словарь: {dictionaryStopwatch.Elapsed.TotalMilliseconds:F4} мс");
    }
}
