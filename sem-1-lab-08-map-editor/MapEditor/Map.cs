
using System;
using System.IO;
using System.Text;

public class Map
{
    private Cell[,] _cells;

    public Player Player { get; private set; }

    public int Width { get; }
    public int Height { get; }

    public Map(int width, int height)
    {
        if (width <= 0 || height <= 0)
        {
            throw new ArgumentException("Размеры карты должны быть положительными.");
        }

        Width = width;
        Height = height;
        _cells = new Cell[height, width];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                _cells[y, x] = new Cell('.');
            }
        }

        Player = new Player(new Position(-1, -1));
    }

    public static Map Load(string fileName)
    {
        string[] lines = File.ReadAllLines(fileName);
        string[] dimensions = lines[0].Split('|');

        int width = int.Parse(dimensions[0]);
        int height = int.Parse(dimensions[1]);

        if (lines.Length != height + 1)
        {
            throw new FormatException("Количество строк карты не соответствует высоте.");
        }

        Map map = new Map(width, height);
        bool playerFound = false;

        for (int y = 0; y < height; y++)
        {
            if (lines[y + 1].Length != width)
            {
                throw new FormatException("Неверная ширина строки карты.");
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = lines[y + 1][x];

                if (symbol == 'P')
                {
                    if (playerFound)
                    {
                        throw new FormatException("На карте найдено несколько игроков.");
                    }

                    map.Player = new Player(new Position(x, y));
                    map._cells[y, x] = new Cell('.');
                    playerFound = true;
                }
                else if (symbol == '#' || symbol == '.' ||
                         symbol == 'W' || symbol == '^')
                {
                    map._cells[y, x] = new Cell(symbol);
                }
                else
                {
                    throw new FormatException("Неизвестный символ карты: " + symbol);
                }
            }
        }

        if (!playerFound)
        {
            throw new FormatException("На карте не найден игрок.");
        }

        return map;
    }

    public void SetCell(int x, int y, char type)
    {
        CheckCoordinates(x, y);

        if (type != '#' && type != '.' && type != 'W' && type != '^')
        {
            throw new ArgumentException("Неизвестный тип клетки.");
        }

        if (Player.Position.X == x && Player.Position.Y == y)
        {
            throw new InvalidOperationException("Нельзя изменить клетку под игроком.");
        }

        _cells[y, x] = new Cell(type);
    }

    public void PlacePlayer(Position position)
    {
        CheckCoordinates(position.X, position.Y);

        if (_cells[position.Y, position.X].Type == '#')
        {
            throw new InvalidOperationException("Нельзя разместить игрока на стене.");
        }

        Player = new Player(position);
    }

    public void MovePlayer(Position position)
    {
        PlacePlayer(position);
    }

    public MapSnapshot CreateSnapshot()
    {
        return new MapSnapshot(
            (Cell[,])_cells.Clone(),
            Player.Position);
    }

    public void Restore(MapSnapshot snapshot)
    {
        _cells = (Cell[,])snapshot.Cells.Clone();
        Player = new Player(snapshot.PlayerPosition);
    }

    public string Display()
    {
        StringBuilder result = new StringBuilder();

        for (int y = 0; y < Height; y++)
        {
            for (int x = 0; x < Width; x++)
            {
                if (Player.Position.X == x && Player.Position.Y == y)
                {
                    result.Append('P');
                }
                else
                {
                    result.Append(_cells[y, x].Type);
                }
            }

            result.AppendLine();
        }

        return result.ToString();
    }

    private void CheckCoordinates(int x, int y)
    {
        if (x < 0 || x >= Width || y < 0 || y >= Height)
        {
            throw new ArgumentOutOfRangeException("Координаты находятся за пределами карты.");
        }
    }
}

public class MapSnapshot
{
    internal Cell[,] Cells { get; }

    public Position PlayerPosition { get; }

    internal MapSnapshot(Cell[,] cells, Position playerPosition)
    {
        Cells = cells;
        PlayerPosition = playerPosition;
    }
}
