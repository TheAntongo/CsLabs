using System;
using System.Collections.Generic;
using System.IO;

class Program
{
    static List<ItemStack> stacks = new List<ItemStack>();

    static void Main()
    {
        string[] lines = File.ReadAllLines("stacks.txt");

        for (int i = 0; i < lines.Length; i++)
        {
            string[] parts = lines[i].Split('|');
            stacks.Add(new ItemStack(parts[0], int.Parse(parts[1])));
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Создать стопку");
            Console.WriteLine("2 - Объединить стопки");
            Console.WriteLine("3 - Уменьшить количество");
            Console.WriteLine("4 - Разделить стопку");
            Console.WriteLine("5 - Сравнить стопки");
            Console.WriteLine("6 - Показать все стопки");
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
                    CreateStack();
                }
                else if (choice == "2")
                {
                    MergeStacks();
                }
                else if (choice == "3")
                {
                    DecreaseStack();
                }
                else if (choice == "4")
                {
                    SplitStack();
                }
                else if (choice == "5")
                {
                    CompareStacks();
                }
                else if (choice == "6")
                {
                    ShowStacks();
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

    static void ShowStacks()
    {
        for (int i = 0; i < stacks.Count; i++)
        {
            Console.WriteLine((i + 1) + ". " + stacks[i]);
        }
    }

    static void CreateStack()
    {
        Console.Write("Название предмета: ");
        string item = Console.ReadLine();

        Console.Write("Количество: ");
        int count = int.Parse(Console.ReadLine());

        stacks.Add(new ItemStack(item, count));
    }

    static void MergeStacks()
    {
        ShowStacks();

        int first = AskIndex("Номер первой стопки: ");
        int second = AskIndex("Номер второй стопки: ");

        ItemStack result = stacks[first] + stacks[second];

        int bigger = first;
        int smaller = second;

        if (second > first)
        {
            bigger = second;
            smaller = first;
        }

        stacks.RemoveAt(bigger);
        stacks.RemoveAt(smaller);
        stacks.Add(result);

        Console.WriteLine("Получилось: " + result);
    }

    static void DecreaseStack()
    {
        ShowStacks();

        int index = AskIndex("Номер стопки: ");

        Console.Write("Сколько убрать: ");
        int amount = int.Parse(Console.ReadLine());

        stacks[index] = stacks[index] - amount;

        Console.WriteLine("Теперь: " + stacks[index]);
    }

    static void SplitStack()
    {
        ShowStacks();

        int index = AskIndex("Номер стопки: ");

        Console.Write("На сколько частей: ");
        int parts = int.Parse(Console.ReadLine());

        ItemStack[] result = stacks[index].Split(parts);

        stacks.RemoveAt(index);

        for (int i = 0; i < result.Length; i++)
        {
            stacks.Add(result[i]);
            Console.WriteLine("Часть " + (i + 1) + ": " + result[i]);
        }
    }

    static void CompareStacks()
    {
        ShowStacks();

        int first = AskIndex("Номер первой стопки: ");
        int second = AskIndex("Номер второй стопки: ");

        if (stacks[first] == stacks[second])
        {
            Console.WriteLine("Стопки одинаковые.");
        }
        else
        {
            Console.WriteLine("Стопки разные.");
        }
    }

    static int AskIndex(string question)
    {
        Console.Write(question);
        return int.Parse(Console.ReadLine()) - 1;
    }
}
