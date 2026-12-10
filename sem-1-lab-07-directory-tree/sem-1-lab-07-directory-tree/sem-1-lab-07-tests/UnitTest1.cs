
using System;
using NUnit.Framework;

[TestFixture]
public class TreeBuilderTests
{
    [Test]
    public void BuildTree_PreservesNesting()
    {
        string[] lines =
        {
            "A",
            "BEGIN B",
            "BEGIN C",
            "END",
            "BEGIN D",
            "END",
            "END",
            "BEGIN E",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Name, Is.EqualTo("A"));
        Assert.That(tree.Children.Count, Is.EqualTo(2));
        Assert.That(tree.Children[0].Name, Is.EqualTo("B"));
        Assert.That(tree.Children[0].Children[0].Name, Is.EqualTo("C"));
        Assert.That(tree.Children[0].Children[1].Name, Is.EqualTo("D"));
        Assert.That(tree.Children[1].Name, Is.EqualTo("E"));
    }

    [Test]
    public void BuildTree_HandlesEmptyLines()
    {
        string[] lines =
        {
            "A",
            "",
            "BEGIN B",
            "",
            "END"
        };

        TreeNode tree = TreeBuilder.Build(lines);

        Assert.That(tree.Children.Count, Is.EqualTo(1));
        Assert.That(tree.Children[0].Name, Is.EqualTo("B"));
    }

    [Test]
    public void BuildTree_ThrowsExceptionWhenEndIsMissing()
    {
        string[] lines =
        {
            "A",
            "BEGIN B"
        };

        Assert.Throws<FormatException>(() => TreeBuilder.Build(lines));
    }

    [Test]
    public void BuildTree_ThrowsExceptionForEmptyInput()
    {
        string[] lines = { };

        Assert.Throws<ArgumentException>(() => TreeBuilder.Build(lines));
    }

    [Test]
    public void BuildTree_ThrowsExceptionForInvalidLine()
    {
        string[] lines =
        {
            "A",
            "UNKNOWN"
        };

        Assert.Throws<FormatException>(() => TreeBuilder.Build(lines));
    }
}
