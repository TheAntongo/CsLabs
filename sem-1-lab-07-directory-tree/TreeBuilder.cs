public static class TreeBuilder
{
    static string[] _lines;
    static int _lineIndex;

    public static TreeNode Build(string[] lines)
    {
        _lines = lines;
        _lineIndex = 1;

        TreeNode root = new TreeNode();
        root.Name = lines[0].Trim();

        ReadChildren(root);

        return root;
    }

    static void ReadChildren(TreeNode parent)
    {
        while (_lineIndex < _lines.Length)
        {
            string line = _lines[_lineIndex].Trim();

            if (line == "END")
            {
                _lineIndex++;
                return;
            }

            if (line.StartsWith("BEGIN "))
            {
                TreeNode child = new TreeNode();
                child.Name = line.Substring(6);
                parent.Children.Add(child);

                _lineIndex++;

                ReadChildren(child);
            }
            else
            {
                _lineIndex++;
            }
        }
    }
}
