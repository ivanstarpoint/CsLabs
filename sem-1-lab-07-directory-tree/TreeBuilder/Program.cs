
using System;
using System.IO;
using System.Collections.Generic;

internal class Program
{
    private static void Main()
    {
        try
        {
            string[] lines = File.ReadAllLines("tree.txt");

            TreeNode root = TreeBuilder.Build(lines);

            Console.WriteLine(root.Name);

            PrintChildren(root, "");
        }
        catch (Exception exception)
        {
            Console.WriteLine("Ошибка: " + exception.Message);
        }

        Console.ReadLine();
    }

    private static void PrintChildren(
        TreeNode parent,
        string prefix)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            TreeNode child = parent.Children[i];

            bool isLast = i == parent.Children.Count - 1;

            string connector = isLast ? "└─" : "├─";

            Console.WriteLine(prefix + connector + child.Name);

            string childPrefix = prefix + (isLast ? "  " : "│ ");

            PrintChildren(child, childPrefix);
        }
    }
}
