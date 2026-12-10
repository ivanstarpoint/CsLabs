
using System;
using System.Collections.Generic;

public class ItemStack
{
    public string Item { get; }
    public int Count { get; }

    public ItemStack(string item, int count)
    {
        if (string.IsNullOrWhiteSpace(item))
        {
            throw new ArgumentException("Название предмета не может быть пустым.");
        }

        if (count <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(count),
                "Количество предметов должно быть больше нуля.");
        }

        Item = item;
        Count = count;
    }

    // Объединение двух стопок одинаковых предметов.
    public static ItemStack operator +(ItemStack first, ItemStack second)
    {
        if (first.Item != second.Item)
        {
            throw new InvalidOperationException(
                "Нельзя объединить стопки разных предметов.");
        }

        return new ItemStack(first.Item, first.Count + second.Count);
    }

    // Уменьшение количества предметов.
    public static ItemStack operator -(ItemStack stack, int amount)
    {
        if (amount <= 0 || amount >= stack.Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(amount),
                "Нельзя вычесть такое количество предметов.");
        }

        return new ItemStack(stack.Item, stack.Count - amount);
    }

    // Разделение стопки на несколько равных частей.
    public List<ItemStack> Split(int parts)
    {
        if (parts <= 0 || parts > Count)
        {
            throw new ArgumentOutOfRangeException(
                nameof(parts),
                "Недопустимое количество частей.");
        }

        List<ItemStack> result = new List<ItemStack>();

        int baseCount = Count / parts;
        int remainder = Count % parts;

        for (int i = 0; i < parts; i++)
        {
            int currentCount = baseCount;

            if (i == 0)
            {
                currentCount += remainder;
            }

            result.Add(new ItemStack(Item, currentCount));
        }

        return result;
    }

    // Сравнение стопок.
    public static bool operator ==(ItemStack first, ItemStack second)
    {
        if (ReferenceEquals(first, second))
        {
            return true;
        }

        if (first is null || second is null)
        {
            return false;
        }

        return first.Item == second.Item && first.Count == second.Count;
    }

    public static bool operator !=(ItemStack first, ItemStack second)
    {
        return !(first == second);
    }

    public override bool Equals(object? obj)
    {
        return obj is ItemStack other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Item, Count);
    }

    public override string ToString()
    {
        return $"{Item} x{Count}";
    }
}
