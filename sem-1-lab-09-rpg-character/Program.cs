using System;
using System.IO;

class Program
{
    static Character character;

    static void Main()
    {
        if (File.Exists("character.txt"))
        {
            character = Character.Load("character.txt");
        }
        else
        {
            character = new Character("Герой", 100);
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать информацию о персонаже");
            Console.WriteLine("2 - Получить урон");
            Console.WriteLine("3 - Восстановить здоровье");
            Console.WriteLine("4 - Получить опыт");
            Console.WriteLine("5 - Повысить уровень");
            Console.WriteLine("6 - Получить золото");
            Console.WriteLine("7 - Потратить золото");
            Console.WriteLine("0 - Выход");
            Console.Write("> ");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                break;
            }

            try
            {
                if (choice == "1")
                {
                    ShowInfo();
                }
                else if (choice == "2")
                {
                    character.TakeDamage(AskNumber("Введите количество урона: "));
                    Console.WriteLine("Здоровье: " + character.Health);
                }
                else if (choice == "3")
                {
                    character.Heal(AskNumber("Введите количество здоровья: "));
                    Console.WriteLine("Здоровье: " + character.Health);
                }
                else if (choice == "4")
                {
                    character.GainExperience(AskNumber("Введите количество опыта: "));
                    Console.WriteLine("Опыт: " + character.Experience);
                    Console.WriteLine("Уровень: " + character.Level);
                }
                else if (choice == "5")
                {
                    character.LevelUp();
                    Console.WriteLine("Новый уровень: " + character.Level);
                }
                else if (choice == "6")
                {
                    character.AddGold(AskNumber("Введите количество золота: "));
                    Console.WriteLine("Золото: " + character.Gold);
                }
                else if (choice == "7")
                {
                    character.SpendGold(AskNumber("Введите количество золота: "));
                    Console.WriteLine("Золото: " + character.Gold);
                }
                else
                {
                    Console.WriteLine("Такой команды нет.");
                }
            }
            catch (ArgumentException error)
            {
                Console.WriteLine("Ошибка: " + error.Message);
            }
            catch (InvalidOperationException error)
            {
                Console.WriteLine("Нельзя выполнить: " + error.Message);
            }
        }
    }

    static void ShowInfo()
    {
        Console.WriteLine();
        Console.WriteLine("Имя: " + character.Name);
        Console.WriteLine("Класс: " + character.ClassName);
        Console.WriteLine("Уровень: " + character.Level);
        Console.WriteLine("Опыт: " + character.Experience + " из " + (character.Level * 100));
        Console.WriteLine("Здоровье: " + character.Health + " из " + character.MaxHealth);
        Console.WriteLine("Золото: " + character.Gold);
        Console.WriteLine("Сила: " + character.Strength);
        Console.WriteLine("Защита: " + character.Defense);
    }

    static int AskNumber(string question)
    {
        Console.Write(question);
        return int.Parse(Console.ReadLine());
    }
}
