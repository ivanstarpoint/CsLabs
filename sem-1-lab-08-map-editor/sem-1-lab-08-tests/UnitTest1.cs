
using NUnit.Framework;

[TestFixture]
public class MapTests
{
    [Test]
    public void Restore_ReturnsSavedPlayerPosition()
    {
        Map map = Map.Load("map.txt");

        MapSnapshot snapshot = map.CreateSnapshot();

        map.MovePlayer(new Position(2, 2));

        map.Restore(snapshot);

        Assert.That(
            map.Player.Position,
            Is.EqualTo(snapshot.PlayerPosition));
    }

    [Test]
    public void Restore_ReturnsSavedCellValues()
    {
        Map map = Map.Load("map.txt");

        MapSnapshot snapshot = map.CreateSnapshot();

        map.SetCell(2, 2, '#');

        map.Restore(snapshot);

        Assert.That(map.Display(), Does.Contain("..W....."));
    }

    [Test]
    public void MovePlayer_ChangesPlayerPosition()
    {
        Map map = Map.Load("map.txt");

        Position newPosition = new Position(2, 2);

        map.MovePlayer(newPosition);

        Assert.That(
            map.Player.Position,
            Is.EqualTo(newPosition));
    }
}
