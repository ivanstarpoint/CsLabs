
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class GameServer
{
    private readonly List<Player> _players = new List<Player>();
    private readonly Dictionary<string, Player> _playersByLogin =
        new Dictionary<string, Player>(StringComparer.OrdinalIgnoreCase);

    public IReadOnlyList<Player> Players => _players;

    public void AddPlayer(Player player)
    {
        if (_playersByLogin.ContainsKey(player.Login))
        {
            throw new InvalidOperationException("Игрок с таким логином уже существует.");
        }

        _players.Add(player);
        _playersByLogin.Add(player.Login, player);
    }

    public void DisconnectPlayer(string login)
    {
        FindByLogin(login).Disconnect();
    }

    public Player FindByLogin(string login)
    {
        if (!_playersByLogin.TryGetValue(login, out Player? player))
        {
            throw new KeyNotFoundException("Игрок не найден.");
        }

        return player;
    }

    public Player FindByLoginInList(string login)
    {
        Player? player = _players.FirstOrDefault(
            player => string.Equals(
                player.Login,
                login,
                StringComparison.OrdinalIgnoreCase));

        if (player == null)
        {
            throw new KeyNotFoundException("Игрок не найден.");
        }

        return player;
    }

    public void ChangePlayerCharacteristics(
        string login,
        int level,
        int health)
    {
        FindByLogin(login).ChangeCharacteristics(level, health);
    }

    public static GameServer Load(string fileName)
    {
        GameServer server = new GameServer();

        string[] lines = File.ReadAllLines(fileName);

        foreach (string line in lines)
        {
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            string[] values = line.Split('|');

            if (values.Length != 4 ||
                !int.TryParse(values[1], out int level) ||
                !int.TryParse(values[2], out int health) ||
                !bool.TryParse(values[3], out bool isOnline))
            {
                throw new FormatException("Неверный формат строки игроков: " + line);
            }

            Player player = new Player(
                values[0],
                level,
                health,
                isOnline);

            server.AddPlayer(player);
        }

        return server;
    }
}
