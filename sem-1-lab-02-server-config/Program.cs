using System;

public static class Program
{
    public static void Main()
    {
        Console.Write("Максимальное количество игроков: ");
        int players = int.Parse(Console.ReadLine());

        Console.Write("Оперативная память (ГБ): ");
        int memoryGb = int.Parse(Console.ReadLine());

        Console.Write("Сервер публичный (да/нет): ");
        bool isPublic = Console.ReadLine() == "да";

        Console.Write("Сервер требует пароль (да/нет): ");
        bool withPassword = Console.ReadLine() == "да";

        Console.WriteLine();
        Console.WriteLine(CheckConfiguration(players, memoryGb, isPublic, withPassword));
    }

    public static string CheckConfiguration(int players, int memoryGb, bool isPublic, bool withPassword)
    {
        if (players <= 0)
        {
            return "Запуск невозможен: количество игроков должно быть больше нуля.";
        }

        if (memoryGb < 2)
        {
            return "Запуск невозможен: серверу недостаточно оперативной памяти.";
        }

        if (players / memoryGb > 7)
        {
            return "Запуск возможен с предупреждением: для такого количества игроков рекомендуется больше оперативной памяти.";
        }

        if (isPublic && withPassword)
        {
            return "Запуск возможен с предупреждением: публичный сервер защищён паролем.";
        }

        return "Сервер готов к запуску.";
    }
}
