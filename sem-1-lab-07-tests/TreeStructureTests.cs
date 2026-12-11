using System.IO;
using NUnit.Framework;

public class TreeStructureTests
{
    private TreeNode _root;

    [SetUp]
    public void SetUp()
    {
        _root = TreeBuilder.Build(File.ReadAllLines("tree.txt"));
    }

    [Test]
    public void Build_FirstLineIsRoot()
    {
        Assert.That(_root.Name, Is.EqualTo("A"));
    }

    [Test]
    public void Build_RootHasTwoChildren()
    {
        Assert.That(_root.Children.Count, Is.EqualTo(2));
        Assert.That(_root.Children[1].Name, Is.EqualTo("E"));
    }

    [Test]
    public void Build_MiddleNodeKeepsBothChildren()
    {
        Assert.That(_root.Children[0].Children.Count, Is.EqualTo(2));
        Assert.That(_root.Children[0].Children[1].Name, Is.EqualTo("D"));
    }

    [Test]
    public void Build_NameStartsWithoutSpace()
    {
        Assert.That(_root.Children[0].Name, Is.EqualTo("B"));
    }

    [Test]
    public void Build_SkipsEmptyLines()
    {
        string[] lines = { "A", "", "BEGIN B", "END" };

        TreeNode root = TreeBuilder.Build(lines);

        Assert.That(root.Children.Count, Is.EqualTo(1));
        Assert.That(root.Children[0].Name, Is.EqualTo("B"));
    }
}
