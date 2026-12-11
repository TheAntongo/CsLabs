using System;
using System.IO;

public class Map
{
    private Cell[,] _cells;
    private int _width;
    private int _height;
    private Player _player;

    public int Width
    {
        get { return _width; }
    }

    public int Height
    {
        get { return _height; }
    }

    public Player Player
    {
        get { return _player; }
    }

    public static Map Load(string path)
    {
        string[] lines = File.ReadAllLines(path);
        string[] size = lines[0].Split('|');

        int width = int.Parse(size[0]);
        int height = int.Parse(size[1]);

        Map map = new Map();
        map._width = width;
        map._height = height;
        map._cells = new Cell[width, height];

        for (int y = 0; y < height; y++)
        {
            string row = lines[y + 1];

            for (int x = 0; x < width; x++)
            {
                if (row[x] == 'P')
                {
                    map._player.Position = new Position(x, y);
                    map._player.IsPlaced = true;
                }
                else if (row[x] == '#')
                {
                    map._cells[x, y].Type = CellType.Wall;
                }
                else if (row[x] == 'W')
                {
                    map._cells[x, y].Type = CellType.Water;
                }
                else if (row[x] == 'L')
                {
                    map._cells[x, y].Type = CellType.Lava;
                }
                else
                {
                    map._cells[x, y].Type = CellType.Ground;
                }
            }
        }

        return map;
    }

    public static Map Create(int width, int height)
    {
        Map map = new Map();
        map._width = width;
        map._height = height;
        map._cells = new Cell[width, height];

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == 0 || y == 0 || x == width - 1 || y == height - 1)
                {
                    map._cells[x, y].Type = CellType.Wall;
                }
            }
        }

        return map;
    }

    public bool SetCell(int x, int y, CellType type)
    {
        if (x < 0 || x >= _width || y < 0 || y >= _height)
        {
            return false;
        }

        _cells[x, y].Type = type;

        return true;
    }

    public bool MovePlayer(Position position)
    {
        if (position.X < 0 || position.X >= _width || position.Y < 0 || position.Y >= _height)
        {
            return false;
        }

        _player.Position = position;
        _player.IsPlaced = true;

        return true;
    }

    public MapSnapshot CreateSnapshot()
    {
        MapSnapshot snapshot = new MapSnapshot();

        snapshot.Cells = (Cell[,])_cells.Clone();
        snapshot.PlayerPosition = _player.Position;
        snapshot.PlayerIsPlaced = _player.IsPlaced;

        return snapshot;
    }

    public void Restore(MapSnapshot snapshot)
    {
        _cells = (Cell[,])snapshot.Cells.Clone();
        _player.Position = snapshot.PlayerPosition;
        _player.IsPlaced = snapshot.PlayerIsPlaced;
    }

    public void Show()
    {
        Console.WriteLine();

        for (int y = 0; y < _height; y++)
        {
            string row = "";

            for (int x = 0; x < _width; x++)
            {
                if (_player.IsPlaced && _player.Position.X == x && _player.Position.Y == y)
                {
                    row += "P";
                }
                else if (_cells[x, y].Type == CellType.Wall)
                {
                    row += "#";
                }
                else if (_cells[x, y].Type == CellType.Water)
                {
                    row += "~";
                }
                else if (_cells[x, y].Type == CellType.Lava)
                {
                    row += "^";
                }
                else
                {
                    row += ".";
                }
            }

            Console.WriteLine(row);
        }

        Console.WriteLine();
    }
}
