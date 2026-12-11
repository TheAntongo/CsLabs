using System.IO;

public class World
{
    private readonly int _width;
    private readonly int _height;

    private readonly char[,] _terrain;
    private readonly GameObject?[,] _objects;

    public Player Player { get; }

    private World(int width, int height, int playerX, int playerY)
    {
        _width = width;
        _height = height;

        _terrain = new char[width, height];
        _objects = new GameObject?[width, height];

        Player = new Player(playerX, playerY);
    }

    public static World Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        int playerX = 0;
        int playerY = 0;

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                if (row[x] == 'P')
                {
                    playerX = x;
                    playerY = y;
                }
            }
        }

        World world = new World(width, height, playerX, playerY);

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                world.CreateCell(row[x], x, y);
            }
        }

        return world;
    }

    public GameObject? FindAt(int x, int y)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height)
        {
            return null;
        }

        return _objects[x, y];
    }

    public string[] GetMapRows()
    {
        string[] rows = new string[_height];

        for (int y = 0; y < _height; y++)
        {
            string row = "";

            for (int x = 0; x < _width; x++)
            {
                GameObject? item = _objects[x, y];

                if (Player.X == x && Player.Y == y)
                {
                    row += "P";
                }
                else if (item != null)
                {
                    row += item.MapSymbol;
                }
                else
                {
                    row += _terrain[x, y];
                }
            }

            rows[y] = row;
        }

        return rows;
    }

    private void CreateCell(char symbol, int x, int y)
    {
        if (symbol == '#')
        {
            _terrain[x, y] = '#';
            return;
        }

        _terrain[x, y] = '.';

        if (symbol == 'M')
        {
            _objects[x, y] = new Monster(x, y);
        }
        else if (symbol == 'F')
        {
            _objects[x, y] = new Campfire(x, y);
        }
        else if (symbol == 'C')
        {
            _objects[x, y] = new Chest(x, y);
        }
    }
}
