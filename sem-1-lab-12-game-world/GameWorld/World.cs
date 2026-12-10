
public class World
{
    private readonly GameObject?[,] _objects;
    private readonly char[,] _map;

    public Player Player { get; }

    private World(GameObject?[,] objects, char[,] map, Player player)
    {
        _objects = objects;
        _map = map;
        Player = player;
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);

        string[] dimensions = lines[0].Split('|');

        int width = int.Parse(dimensions[0]);
        int height = int.Parse(dimensions[1]);

        if (lines.Length != height + 1)
        {
            throw new FormatException("Неверная высота карты.");
        }

        var objects = new GameObject?[height, width];
        var map = new char[height, width];
        var player = new Player();

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            if (row.Length != width)
            {
                throw new FormatException("Неверная ширина строки карты.");
            }

            for (int x = 0; x < width; x++)
            {
                char symbol = row[x];

                map[y, x] = symbol;

                switch (symbol)
                {
                    case 'M':
                        objects[y, x] = new Monster(x, y);
                        break;

                    case 'F':
                        objects[y, x] = new Campfire(x, y);
                        break;

                    case 'C':
                        objects[y, x] = new Chest(x, y);
                        break;

                    case '#':
                    case '.':
                    case 'P':
                        break;

                    default:
                        throw new FormatException(
                            $"Неизвестный символ карты: {symbol}");
                }
            }
        }

        return new World(objects, map, player);
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || y < 0 ||
            y >= _objects.GetLength(0) ||
            x >= _objects.GetLength(1))
        {
            return null;
        }

        return _objects[y, x];
    }

    public IReadOnlyList<string> GetMapRows()
    {
        var rows = new string[_map.GetLength(0)];

        for (int y = 0; y < _map.GetLength(0); y++)
        {
            var row = new char[_map.GetLength(1)];

            for (int x = 0; x < _map.GetLength(1); x++)
            {
                row[x] = _objects[y, x]?.MapSymbol ?? _map[y, x];
            }

            rows[y] = new string(row);
        }

        return rows;
    }
}
