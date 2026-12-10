
using System;
using System.IO;

internal class Program
{
    private static void Main()
    {
        try
        {
            Character character = LoadCharacter("character.txt");

            bool isRunning = true;

            while (isRunning)
            {
                Console.WriteLine();
                Console.WriteLine("=== УПРАВЛЕНИЕ ПЕРСОНАЖЕМ ===");
                Console.WriteLine("1 - Показать информацию");
                Console.WriteLine("2 - Получить урон");
                Console.WriteLine("3 - Восстановить здоровье");
                Console.WriteLine("4 - Получить опыт");
                Console.WriteLine("5 - Получить золото");
                Console.WriteLine("6 - Потратить золото");
                Console.WriteLine("7 - Повысить уровень");
                Console.WriteLine("0 - Выход");
                Console.Write("Выберите действие: ");

                string? choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.WriteLine();
                            Console.WriteLine(character.GetInfo());
                            break;

                        case "2":
                            character.TakeDamage(ReadInt("Введите урон: "));
                            Console.WriteLine("Персонаж получил урон.");
                            break;

                        case "3":
                            character.RestoreHealth(ReadInt("Введите количество здоровья: "));
                            Console.WriteLine("Здоровье восстановлено.");
                            break;

                        case "4":
                            character.GainExperience(ReadInt("Введите количество опыта: "));
                            Console.WriteLine("Опыт получен.");
                            break;

                        case "5":
                            character.GainGold(ReadInt("Введите количество золота: "));
                            Console.WriteLine("Золото получено.");
                            break;

                        case "6":
                            character.SpendGold(ReadInt("Введите количество золота: "));
                            Console.WriteLine("Золото потрачено.");
                            break;

                        case "7":
                            character.LevelUp();
                            Console.WriteLine("Уровень повышен!");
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

            Console.WriteLine("Программа завершена.");
        }
        catch (Exception exception)
        {
            Console.WriteLine("Не удалось загрузить персонажа: " + exception.Message);
        }
    }

    private static Character LoadCharacter(string fileName)
    {
        string[] values = File.ReadAllText(fileName).Trim().Split('|');

        if (values.Length != 8)
        {
            throw new FormatException("Неверный формат файла персонажа.");
        }

        return new Character(
            values[0],
            values[1],
            int.Parse(values[2]),
            int.Parse(values[3]),
            int.Parse(values[4]),
            int.Parse(values[5]),
            int.Parse(values[6]),
            int.Parse(values[7]));
    }

    private static int ReadInt(string message)
    {
        Console.Write(message);

        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int value))
        {
            throw new FormatException("Введите целое число.");
        }

        return value;
    }
}
