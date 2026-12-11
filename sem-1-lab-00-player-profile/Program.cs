using System;

class Program
{
    static void Main()
    {
        Console.Write("Введите игровой ник: ");
        string nick = Console.ReadLine();

        Console.Write("Введите возраст: ");
        int age = int.Parse(Console.ReadLine());

        Console.Write("Введите страну: ");
        string country = Console.ReadLine();

        Console.Write("Введите класс персонажа: ");
        string playerClass = Console.ReadLine();

        Console.Write("Введите уровень: ");
        int level = int.Parse(Console.ReadLine());

        Console.WriteLine();
        Console.WriteLine("===== КАРТОЧКА ИГРОКА =====");
        Console.WriteLine("Ник: " + nick);
        Console.WriteLine("Возраст: " + age);
        Console.WriteLine("Страна: " + country);
        Console.WriteLine("Класс: " + playerClass);
        Console.WriteLine("Уровень: " + level);
        Console.WriteLine("===========================");
    }
}
