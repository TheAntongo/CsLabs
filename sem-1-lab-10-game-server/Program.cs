using System;
using System.Diagnostics;

class Program
{
    static GameServer server;

    static void Main()
    {
        server = GameServer.Load("players.csv");

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Подключить игрока");
            Console.WriteLine("2 - Отключить игрока");
            Console.WriteLine("3 - Показать всех игроков");
            Console.WriteLine("4 - Найти игрока");
            Console.WriteLine("5 - Изменить характеристики");
            Console.WriteLine("6 - Сравнить скорость поиска");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                break;
            }

            if (choice == "1")
            {
                Connect();
            }
            else if (choice == "2")
            {
                Disconnect();
            }
            else if (choice == "3")
            {
                ShowAll();
            }
            else if (choice == "4")
            {
                Find();
            }
            else if (choice == "5")
            {
                ChangeStats();
            }
            else if (choice == "6")
            {
                CompareSearch();
            }
            else
            {
                Console.WriteLine("Такой команды нет.");
            }
        }
    }

    static void Connect()
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine();

        if (server.FindByLogin(login) != null)
        {
            Console.WriteLine("Такой игрок уже есть.");
            return;
        }

        Console.Write("Уровень: ");
        int level = int.Parse(Console.ReadLine());

        Console.Write("Здоровье: ");
        int health = int.Parse(Console.ReadLine());

        Player player = new Player();
        player.Login = login;
        player.Level = level;
        player.Health = health;
        player.IsOnline = true;

        server.AddPlayer(player);

        Console.WriteLine("Игрок добавлен.");
    }

    static void Disconnect()
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine();

        if (server.Disconnect(login))
        {
            Console.WriteLine("Игрок отключён.");
        }
        else
        {
            Console.WriteLine("Игрок не найден.");
        }
    }

    static void ShowAll()
    {
        for (int i = 0; i < server.Players.Count; i++)
        {
            Player player = server.Players[i];

            Console.WriteLine(player.Login + " | уровень " + player.Level
                + " | здоровье " + player.Health
                + " | в сети " + player.IsOnline);
        }
    }

    static void Find()
    {
        Console.Write("Введите логин: ");
        Player player = server.FindByLogin(Console.ReadLine());

        if (player == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        Console.WriteLine(player.Login + " | уровень " + player.Level
            + " | здоровье " + player.Health
            + " | в сети " + player.IsOnline);
    }

    static void ChangeStats()
    {
        Console.Write("Введите логин: ");
        string login = Console.ReadLine();

        Console.Write("Новый уровень: ");
        int level = int.Parse(Console.ReadLine());

        Console.Write("Новое здоровье: ");
        int health = int.Parse(Console.ReadLine());

        if (server.ChangeStats(login, level, health))
        {
            Console.WriteLine("Характеристики изменены.");
        }
        else
        {
            Console.WriteLine("Игрок не найден или значения не подходят.");
        }
    }

    static void CompareSearch()
    {
        Console.Write("Введите логин для поиска: ");
        string login = Console.ReadLine();

        if (server.FindByLogin(login) == null)
        {
            Console.WriteLine("Игрок не найден.");
            return;
        }

        int times = 100000;

        Stopwatch stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < times; i++)
        {
            server.FindByLoginInList(login);
        }

        stopwatch.Stop();
        Console.WriteLine("Поиск по списку: " + stopwatch.Elapsed.TotalMilliseconds.ToString("F3") + " мс");

        stopwatch = Stopwatch.StartNew();

        for (int i = 0; i < times; i++)
        {
            server.FindByLogin(login);
        }

        stopwatch.Stop();
        Console.WriteLine("Поиск по словарю: " + stopwatch.Elapsed.TotalMilliseconds.ToString("F3") + " мс");
    }
}
