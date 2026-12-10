using System.Text;
using GameReplay;

public class GameSession : IReplaySession
{
    private readonly World _world;
    private readonly List<ReplayCell> _targets;
    private readonly StringBuilder _log;

    private int _completedSteps;
    private ReplayCell? _lastTarget;

    public GameSession()
    {
        string directory = AppContext.BaseDirectory;

        string worldPath = Path.Combine(directory, "world.txt");
        string interactionsPath = Path.Combine(directory, "interactions.txt");

        _world = World.Load(worldPath);
        _targets = LoadTargets(interactionsPath);
        _log = new StringBuilder();

        _completedSteps = 0;
        _lastTarget = null;
    }

    public ReplayFrame GetFrame()
    {
        return new ReplayFrame(
            _world.GetMapRows(),
            _world.Player.Health,
            _completedSteps,
            _targets.Count,
            _lastTarget,
            _log.ToString());
    }

    public void Step()
    {
        if (_completedSteps >= _targets.Count)
        {
            return;
        }

        ReplayCell target = _targets[_completedSteps];
        _lastTarget = target;

        GameObject? gameObject = _world.FindAt(target.X, target.Y);

        string result;

        if (gameObject == null)
        {
            result = "Объект для взаимодействия отсутствует.";
        }
        else
        {
            result = gameObject.Interact(_world.Player);
        }

        int stepNumber = _completedSteps + 1;

        _log.AppendGameEvent(
            $"Ход {stepNumber} | ({target.X}, {target.Y}) | {result}");

        _completedSteps++;

        if (_completedSteps == _targets.Count)
        {
            _log.AppendGameEvent(
                $"Итоговое здоровье: {_world.Player.Health}.");

            File.WriteAllText(
                Path.Combine(Environment.CurrentDirectory, "game.log"),
                _log.ToString());
        }
    }

    private static List<ReplayCell> LoadTargets(string path)
    {
        string[] lines = File.ReadAllLines(path);

        var targets = new List<ReplayCell>();

        foreach (string line in lines)
        {
            string[] coordinates = line.Split('|');

            int x = int.Parse(coordinates[0]);
            int y = int.Parse(coordinates[1]);

            targets.Add(new ReplayCell(x, y));
        }

        return targets;
    }
}