
using System;
using System.Collections.Generic;
using NUnit.Framework;

[TestFixture]
public class GameServerTests
{
    [Test]
    public void FindByLogin_ReturnsExpectedPlayer()
    {
        GameServer server = CreateServer();

        Player player = server.FindByLogin("PixelMage");

        Assert.That(player.Level, Is.EqualTo(12));
        Assert.That(player.Health, Is.EqualTo(75));
    }

    [Test]
    public void FindByLoginInList_ReturnsExpectedPlayer()
    {
        GameServer server = CreateServer();

        Player player = server.FindByLoginInList("PixelMage");

        Assert.That(player.Login, Is.EqualTo("PixelMage"));
    }

    [Test]
    public void AddPlayer_ThrowsExceptionForDuplicateLogin()
    {
        GameServer server = CreateServer();

        Player duplicate = new Player("PixelMage", 5, 50, true);

        Assert.Throws<InvalidOperationException>(
            () => server.AddPlayer(duplicate));
    }

    [Test]
    public void DisconnectPlayer_ChangesOnlineStatus()
    {
        GameServer server = CreateServer();

        server.DisconnectPlayer("NorthernFox");

        Assert.That(
            server.FindByLogin("NorthernFox").IsOnline,
            Is.False);
    }

    [Test]
    public void ChangePlayerCharacteristics_UpdatesPlayer()
    {
        GameServer server = CreateServer();

        server.ChangePlayerCharacteristics("PixelMage", 8, 69);

        Player player = server.FindByLogin("PixelMage");

        Assert.That(player.Level, Is.EqualTo(8));
        Assert.That(player.Health, Is.EqualTo(69));
    }

    [Test]
    public void FindByLogin_ThrowsExceptionForUnknownLogin()
    {
        GameServer server = CreateServer();

        Assert.Throws<KeyNotFoundException>(
            () => server.FindByLogin("UnknownPlayer"));
    }

    private static GameServer CreateServer()
    {
        GameServer server = new GameServer();

        server.AddPlayer(new Player("NorthernFox", 18, 100, true));
        server.AddPlayer(new Player("PixelMage", 12, 75, true));
        server.AddPlayer(new Player("StoneWolf", 9, 0, false));

        return server;
    }
}
