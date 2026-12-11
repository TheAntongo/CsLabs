using System;

class Program
{
    static void Main()
    {
        Console.Write("Название сервера: ");
        string server = Console.ReadLine();

        Console.Write("Игроков онлайн: ");
        int online = int.Parse(Console.ReadLine());

        Console.Write("Максимум игроков: ");
        int maxPlayers = int.Parse(Console.ReadLine());

        Console.Write("Загрузка процессора (в процентах): ");
        int cpu = int.Parse(Console.ReadLine());

        Console.Write("Занято оперативной памяти (ГБ): ");
        int ramUsed = int.Parse(Console.ReadLine());

        Console.Write("Всего оперативной памяти (ГБ): ");
        int ramAll = int.Parse(Console.ReadLine());

        double fill = online * 100.0 / maxPlayers;
        double ram = ramUsed * 100.0 / ramAll;
        bool hasFreeSlots = online < maxPlayers;

        Console.WriteLine();
        Console.WriteLine("--- Сводка по серверу " + server + " ---");
        Console.WriteLine("Игроков онлайн: " + online + " из " + maxPlayers);
        Console.WriteLine("Заполненность: " + fill.ToString("F1") + " %");
        Console.WriteLine("Загрузка процессора: " + cpu + " %");
        Console.WriteLine("Память: " + ramUsed + " из " + ramAll + " ГБ");
        Console.WriteLine("Использование памяти: " + ram.ToString("F1") + " %");
        Console.WriteLine("Есть свободные места: " + hasFreeSlots);
    }
}
