
using System;
using System.Collections.Generic;

public class TreeNode
{
    public string Name { get; set; }

    public List<TreeNode> Children { get; }

    public TreeNode(string name)
    {
        Name = name;
        Children = new List<TreeNode>();
    }
}

public class TreeBuilder
{
    public static TreeNode Build(string[] lines)
    {
        if (lines == null || lines.Length == 0)
        {
            throw new ArgumentException("Описание дерева пустое.");
        }

        int lineIndex = 0;

        while (lineIndex < lines.Length &&
               string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex >= lines.Length)
        {
            throw new ArgumentException("Не найден корневой каталог.");
        }

        string rootName = lines[lineIndex].Trim();
        TreeNode root = new TreeNode(rootName);

        lineIndex++;

        BuildChildren(root, lines, ref lineIndex, false);

        return root;
    }

    private static void BuildChildren(
        TreeNode parent,
        string[] lines,
        ref int lineIndex,
        bool expectsEnd)
    {
        while (lineIndex < lines.Length)
        {
            string line = lines[lineIndex].Trim();

            if (string.IsNullOrWhiteSpace(line))
            {
                lineIndex++;
                continue;
            }

            if (line == "END")
            {
                lineIndex++;
                return;
            }

            if (!line.StartsWith("BEGIN "))
            {
                throw new FormatException(
                    $"Неожиданная строка: {line}");
            }

            string name = line.Substring(6).Trim();

            if (name.Length == 0)
            {
                throw new FormatException("Не указано имя каталога.");
            }

            TreeNode child = new TreeNode(name);
            parent.Children.Add(child);

            lineIndex++;

            BuildChildren(child, lines, ref lineIndex, true);
        }

        if (expectsEnd)
        {
            throw new FormatException(
                $"Не найден END для каталога {parent.Name}.");
        }
    }
}
