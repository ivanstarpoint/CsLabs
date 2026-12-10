
using System;
using NUnit.Framework;

[TestFixture]
public class CharacterTests
{
    [Test]
    public void TakeDamage_DoesNotMakeHealthNegative()
    {
        Character character = CreateCharacter();

        character.TakeDamage(150);

        Assert.That(character.Health, Is.EqualTo(0));
    }

    [Test]
    public void RestoreHealth_DoesNotExceedMaximum()
    {
        Character character = CreateCharacter();

        character.TakeDamage(50);
        character.RestoreHealth(100);

        Assert.That(character.Health, Is.EqualTo(100));
    }

    [Test]
    public void SpendGold_ThrowsExceptionWhenGoldIsInsufficient()
    {
        Character character = CreateCharacter();

        Assert.Throws<InvalidOperationException>(
            () => character.SpendGold(1000));
    }

    [Test]
    public void GainExperience_DoesNotAcceptNegativeValue()
    {
        Character character = CreateCharacter();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => character.GainExperience(-10));
    }

    [Test]
    public void LevelUp_IncreasesLevel()
    {
        Character character = CreateCharacter();

        character.LevelUp();

        Assert.That(character.Level, Is.EqualTo(2));
    }

    [Test]
    public void Constructor_DoesNotAcceptEmptyName()
    {
        Assert.Throws<ArgumentException>(() =>
            new Character("", "Mage", 100, 1, 0, 50, 12, 5));
    }

    private static Character CreateCharacter()
    {
        return new Character("Aria", "Mage", 100, 1, 0, 50, 12, 5);
    }
}
