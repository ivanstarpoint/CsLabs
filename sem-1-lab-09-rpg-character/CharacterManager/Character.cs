
using System;

public class Character
{
    public string Name { get; }
    public string CharacterClass { get; }
    public int Level { get; private set; }
    public int Experience { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; }
    public int Gold { get; private set; }
    public int Strength { get; private set; }
    public int Defense { get; private set; }

    public Character(
        string name,
        string characterClass,
        int maxHealth,
        int level,
        int experience,
        int gold,
        int strength,
        int defense)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя персонажа не может быть пустым.");

        if (string.IsNullOrWhiteSpace(characterClass))
            throw new ArgumentException("Класс персонажа не может быть пустым.");

        if (maxHealth <= 0 || level < 1 ||
            experience < 0 || gold < 0 ||
            strength < 0 || defense < 0)
            throw new ArgumentOutOfRangeException(
                "Характеристики персонажа имеют недопустимые значения.");

        Name = name;
        CharacterClass = characterClass;
        MaxHealth = maxHealth;
        Health = maxHealth;
        Level = level;
        Experience = experience;
        Gold = gold;
        Strength = strength;
        Defense = defense;
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
            throw new ArgumentOutOfRangeException(nameof(damage));

        Health = Math.Max(0, Health - damage);
    }

    public void RestoreHealth(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Health = Math.Min(MaxHealth, Health + amount);
    }

    public void GainExperience(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Experience += amount;
    }

    public void LevelUp()
    {
        Level++;
    }

    public void GainGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        Gold += amount;
    }

    public void SpendGold(int amount)
    {
        if (amount < 0)
            throw new ArgumentOutOfRangeException(nameof(amount));

        if (amount > Gold)
            throw new InvalidOperationException("Недостаточно золота.");

        Gold -= amount;
    }

    public string GetInfo()
    {
        return
            $"Имя: {Name}\n" +
            $"Класс: {CharacterClass}\n" +
            $"Уровень: {Level}\n" +
            $"Опыт: {Experience}\n" +
            $"Здоровье: {Health}/{MaxHealth}\n" +
            $"Золото: {Gold}\n" +
            $"Сила: {Strength}\n" +
            $"Защита: {Defense}";
    }
}
