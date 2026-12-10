
using System;
using System.Linq;
using NUnit.Framework;

[TestFixture]
public class ItemStackTests
{
    [Test]
    public void Split_DistributesRemainderToFirstStack()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        var result = stack.Split(3);

        Assert.That(
            result.Select(x => x.Count),
            Is.EqualTo(new[] { 4, 3, 3 }));
    }

    [Test]
    public void Add_CombinesStacksOfSameItem()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);

        ItemStack result = first + second;

        Assert.That(result.Item, Is.EqualTo("Камень"));
        Assert.That(result.Count, Is.EqualTo(65));
    }

    [Test]
    public void Add_ThrowsExceptionForDifferentItems()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Факел", 40);

        Assert.Throws<InvalidOperationException>(
            () =>
            {
                ItemStack result = first + second;
            });
    }

    [Test]
    public void Subtract_DecreasesStackCount()
    {
        ItemStack stack = new ItemStack("Факел", 100);

        ItemStack result = stack - 30;

        Assert.That(result.Count, Is.EqualTo(70));
    }

    [Test]
    public void Equal_ReturnsTrueForIdenticalStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 25);

        Assert.That(first == second, Is.True);
        Assert.That(first != second, Is.False);
    }

    [Test]
    public void NotEqual_ReturnsTrueForDifferentStacks()
    {
        ItemStack first = new ItemStack("Камень", 25);
        ItemStack second = new ItemStack("Камень", 40);

        Assert.That(first != second, Is.True);
    }

    [Test]
    public void Split_ThrowsExceptionForInvalidParts()
    {
        ItemStack stack = new ItemStack("Камень", 10);

        Assert.Throws<ArgumentOutOfRangeException>(
            () => stack.Split(0));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => stack.Split(11));
    }

    [Test]
    public void ToString_ReturnsFormattedStack()
    {
        ItemStack stack = new ItemStack("Железный слиток", 8);

        Assert.That(
            stack.ToString(),
            Is.EqualTo("Железный слиток x8"));
    }
}
