using System;
using System.IO;

class Program
{
    static void Main()
    {
        string[] lines = File.ReadAllLines("tree.txt");

        TreeNode root = TreeBuilder.Build(lines);

        Console.WriteLine(root.Name);
        PrintChildren(root, "");
    }

    static void PrintChildren(TreeNode parent, string prefix)
    {
        for (int i = 0; i < parent.Children.Count; i++)
        {
            TreeNode child = parent.Children[i];

            if (i == parent.Children.Count - 1)
            {
                Console.WriteLine(prefix + "└─" + child.Name);
                PrintChildren(child, prefix + "  ");
            }
            else
            {
                Console.WriteLine(prefix + "├─" + child.Name);
                PrintChildren(child, prefix + "│ ");
            }
        }
    }
}
