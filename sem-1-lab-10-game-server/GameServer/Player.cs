
using System;

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string login, int level, int health, bool isOnline)
    {
        if (string.IsNullOrWhiteSpace(login))
        {
            throw new ArgumentException("Логин не может быть пустым.");
        }

        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level));
        }

        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health));
        }

        Login = login;
        Level = level;
        Health = health;
        IsOnline = isOnline;
    }

    public void Connect()
    {
        IsOnline = true;
    }

    public void Disconnect()
    {
        IsOnline = false;
    }

    public void ChangeCharacteristics(int level, int health)
    {
        if (level < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(level));
        }

        if (health < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(health));
        }

        Level = level;
        Health = health;
    }

    public override string ToString()
    {
        string status = IsOnline ? "В сети" : "Не в сети";

        return $"{Login} | Уровень: {Level} | Здоровье: {Health} | {status}";
    }
}
