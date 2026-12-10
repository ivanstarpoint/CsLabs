
using System;

internal class Program
{
    private static void Main(string[] args)
    {
        Map map = Map.Load("map.txt");
        MapSnapshot? snapshot = null;

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("=== РЕДАКТОР КАРТ ===");
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        Console.WriteLine(map.Display());
                        break;

                    case "2":
                        Console.Write("Введите X: ");
                        int x = int.Parse(Console.ReadLine()!);

                        Console.Write("Введите Y: ");
                        int y = int.Parse(Console.ReadLine()!);

                        Console.Write("Тип клетки (#, ., W, ^): ");
                        string? cellType = Console.ReadLine();

                        if (cellType == null || cellType.Length != 1)
                        {
                            Console.WriteLine("Введите один символ.");
                            break;
                        }

                        map.SetCell(x, y, cellType[0]);
                        Console.WriteLine("Клетка изменена.");
                        break;

                    case "3":
                        Console.Write("Новая координата X: ");
                        int playerX = int.Parse(Console.ReadLine()!);

                        Console.Write("Новая координата Y: ");
                        int playerY = int.Parse(Console.ReadLine()!);

                        map.MovePlayer(new Position(playerX, playerY));
                        Console.WriteLine("Игрок перемещён.");
                        break;

                    case "4":
                        snapshot = map.CreateSnapshot();
                        Console.WriteLine("Снимок карты создан.");
                        break;

                    case "5":
                        if (snapshot == null)
                        {
                            Console.WriteLine("Сначала создайте снимок карты.");
                            break;
                        }

                        map.Restore(snapshot);
                        Console.WriteLine("Снимок восстановлен.");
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

        Console.WriteLine("Редактор закрыт.");
    }
}
