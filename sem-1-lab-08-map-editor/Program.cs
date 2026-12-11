using System;

class Program
{
    static Map map;
    static MapSnapshot snapshot;
    static bool hasSnapshot = false;

    static void Main()
    {
        map = Map.Load("map.txt");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать карту");
            Console.WriteLine("2 - Изменить клетку");
            Console.WriteLine("3 - Переместить игрока");
            Console.WriteLine("4 - Создать снимок карты");
            Console.WriteLine("5 - Восстановить снимок");
            Console.WriteLine("6 - Создать новую карту");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                break;
            }

            if (choice == "1")
            {
                map.Show();
            }
            else if (choice == "2")
            {
                ChangeCell();
            }
            else if (choice == "3")
            {
                MovePlayer();
            }
            else if (choice == "4")
            {
                snapshot = map.CreateSnapshot();
                hasSnapshot = true;
                Console.WriteLine("Снимок создан.");
            }
            else if (choice == "5")
            {
                if (hasSnapshot)
                {
                    map.Restore(snapshot);
                    Console.WriteLine("Карта восстановлена.");
                    map.Show();
                }
                else
                {
                    Console.WriteLine("Снимка ещё нет.");
                }
            }
            else if (choice == "6")
            {
                CreateMap();
            }
            else
            {
                Console.WriteLine("Такой команды нет.");
            }
        }
    }

    static void ChangeCell()
    {
        Console.Write("Введите координату X: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Введите координату Y: ");
        int y = int.Parse(Console.ReadLine());

        Console.WriteLine("1 - Земля");
        Console.WriteLine("2 - Стена");
        Console.WriteLine("3 - Вода");
        Console.WriteLine("4 - Лава");
        Console.Write("> ");

        string type = Console.ReadLine();
        CellType cellType = CellType.Ground;

        if (type == "2")
        {
            cellType = CellType.Wall;
        }
        else if (type == "3")
        {
            cellType = CellType.Water;
        }
        else if (type == "4")
        {
            cellType = CellType.Lava;
        }

        if (map.SetCell(x, y, cellType))
        {
            Console.WriteLine("Клетка изменена.");
        }
        else
        {
            Console.WriteLine("Таких координат на карте нет.");
        }

        map.Show();
    }

    static void MovePlayer()
    {
        Console.Write("X: ");
        int x = int.Parse(Console.ReadLine());

        Console.Write("Y: ");
        int y = int.Parse(Console.ReadLine());

        if (map.MovePlayer(new Position(x, y)))
        {
            Console.WriteLine("Игрок перемещён.");
        }
        else
        {
            Console.WriteLine("Игрок не может выйти за пределы карты.");
        }

        map.Show();
    }

    static void CreateMap()
    {
        Console.Write("Ширина карты: ");
        int width = int.Parse(Console.ReadLine());

        Console.Write("Высота карты: ");
        int height = int.Parse(Console.ReadLine());

        if (width < 3 || height < 3)
        {
            Console.WriteLine("Размер должен быть не меньше 3.");
            return;
        }

        map = Map.Create(width, height);
        hasSnapshot = false;

        Console.WriteLine("Создана новая карта.");
        map.Show();
    }
}
