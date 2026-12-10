
using System;
using System.Collections.Generic;
using System.IO;

internal class Program
{
    private static void Main()
    {
        List<ItemStack> stacks = LoadStacks("stacks.txt");

        bool isRunning = true;

        while (isRunning)
        {
            Console.WriteLine();
            Console.WriteLine("=== ИНВЕНТАРЬ TERRARIA ===");
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Разделить стопку");
            Console.WriteLine("4 - Сравнить стопки");
            Console.WriteLine("5 - Уменьшить количество предметов");
            Console.WriteLine("6 - Показать все стопки");
            Console.WriteLine("0 - Выход");
            Console.Write("Выберите действие: ");

            string? choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateStack(stacks);
                        break;

                    case "2":
                        MergeStacks(stacks);
                        break;

                    case "3":
                        SplitStack(stacks);
                        break;

                    case "4":
                        CompareStacks(stacks);
                        break;

                    case "5":
                        DecreaseStack(stacks);
                        break;

                    case "6":
                        ShowStacks(stacks);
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
    }

    private static List<ItemStack> LoadStacks(string fileName)
    {
        List<ItemStack> stacks = new List<ItemStack>();

        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] values = line.Split('|');

            if (values.Length != 2 ||
                !int.TryParse(values[1], out int count))
            {
                throw new FormatException("Неверный формат строки: " + line);
            }

            stacks.Add(new ItemStack(values[0], count));
        }

        return stacks;
    }

    private static void CreateStack(List<ItemStack> stacks)
    {
        Console.Write("Название предмета: ");
        string? item = Console.ReadLine();

        int count = ReadInt("Количество: ");

        stacks.Add(new ItemStack(item ?? "", count));

        Console.WriteLine("Стопка создана.");
    }

    private static void MergeStacks(List<ItemStack> stacks)
    {
        ShowStacks(stacks);

        int firstIndex = ReadInt("Номер первой стопки: ") - 1;
        int secondIndex = ReadInt("Номер второй стопки: ") - 1;

        CheckIndex(stacks, firstIndex);
        CheckIndex(stacks, secondIndex);

        ItemStack result = stacks[firstIndex] + stacks[secondIndex];

        stacks[firstIndex] = result;
        stacks.RemoveAt(secondIndex);

        Console.WriteLine("Результат: " + result);
    }

    private static void SplitStack(List<ItemStack> stacks)
    {
        ShowStacks(stacks);

        int index = ReadInt("Номер стопки: ") - 1;
        CheckIndex(stacks, index);

        int parts = ReadInt("На сколько частей разделить: ");

        List<ItemStack> result = stacks[index].Split(parts);

        stacks.RemoveAt(index);
        stacks.InsertRange(index, result);

        Console.WriteLine("Стопка разделена:");

        foreach (ItemStack stack in result)
        {
            Console.WriteLine(stack);
        }
    }

    private static void CompareStacks(List<ItemStack> stacks)
    {
        ShowStacks(stacks);

        int firstIndex = ReadInt("Номер первой стопки: ") - 1;
        int secondIndex = ReadInt("Номер второй стопки: ") - 1;

        CheckIndex(stacks, firstIndex);
        CheckIndex(stacks, secondIndex);

        if (stacks[firstIndex] == stacks[secondIndex])
        {
            Console.WriteLine("Стопки одинаковые.");
        }
        else
        {
            Console.WriteLine("Стопки отличаются.");
        }
    }

    private static void DecreaseStack(List<ItemStack> stacks)
    {
        ShowStacks(stacks);

        int index = ReadInt("Номер стопки: ") - 1;
        CheckIndex(stacks, index);

        int amount = ReadInt("Сколько предметов убрать: ");

        stacks[index] = stacks[index] - amount;

        Console.WriteLine("Результат: " + stacks[index]);
    }

    private static void ShowStacks(List<ItemStack> stacks)
    {
        Console.WriteLine();
        Console.WriteLine("=== СТОПКИ ПРЕДМЕТОВ ===");

        if (stacks.Count == 0)
        {
            Console.WriteLine("Инвентарь пуст.");
            return;
        }

        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {stacks[i]}");
        }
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

    private static void CheckIndex(List<ItemStack> stacks, int index)
    {
        if (index < 0 || index >= stacks.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(index),
                "Стопки с таким номером нет.");
        }
    }
}
