using System;
using System.IO;

public static class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");
        LogEntry[] entries = ParseLog(lines);

        Console.WriteLine("Всего записей: " + entries.Length);
        Console.WriteLine("Статус сервера: " + GetServerStatus(entries));
        Console.WriteLine("Warning: " + CountByLevel(entries, "Warning"));
        Console.WriteLine("Error: " + CountByLevel(entries, "Error"));
        Console.WriteLine("Fatal: " + CountByLevel(entries, "Fatal"));
        Console.WriteLine();

        Console.WriteLine("Записи за 02.09.2026:");
        PrintEntries(FilterByDate(entries, new DateTime(2026, 9, 2)));

        Console.WriteLine();
        Console.WriteLine("Записи категории Database:");
        PrintEntries(FilterByCategory(entries, "Database"));

        Console.WriteLine();
        Console.WriteLine("Поиск по слову \"сервер\":");
        PrintEntries(Search(entries, "сервер"));
    }

    public static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] entries = new LogEntry[lines.Length];

        for (int i = 0; i < lines.Length; i++)
        {
            LogEntry entry = new LogEntry();

            entry.Timestamp = DateTime.Parse(lines[i].Substring(0, 23));

            int firstOpen = lines[i].IndexOf('[');
            int firstClose = lines[i].IndexOf(']', firstOpen);
            int secondOpen = lines[i].IndexOf('[', firstClose);
            int secondClose = lines[i].IndexOf(']', secondOpen);

            entry.Level = lines[i].Substring(firstOpen + 1, firstClose - firstOpen - 1);
            entry.Category = lines[i].Substring(secondOpen + 1, secondClose - secondOpen - 1);
            entry.Message = lines[i].Substring(secondClose + 2);

            entries[i] = entry;
        }

        return entries;
    }

    public static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                count++;
            }
        }

        LogEntry[] result = new LogEntry[count];
        int index = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Timestamp.Date == date.Date)
            {
                result[index] = entries[i];
                index++;
            }
        }

        return result;
    }

    public static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }

        LogEntry[] result = new LogEntry[count];
        int index = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                result[index] = entries[i];
                index++;
            }
        }

        return result;
    }

    public static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                count++;
            }
        }

        LogEntry[] result = new LogEntry[count];
        int index = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Category == category)
            {
                result[index] = entries[i];
                index++;
            }
        }

        return result;
    }

    public static LogEntry[] Search(LogEntry[] entries, string text)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.ToLower().Contains(text.ToLower()))
            {
                count++;
            }
        }

        LogEntry[] result = new LogEntry[count];
        int index = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Message.ToLower().Contains(text.ToLower()))
            {
                result[index] = entries[i];
                index++;
            }
        }

        return result;
    }

    public static int CountByLevel(LogEntry[] entries, string level)
    {
        int count = 0;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == level)
            {
                count++;
            }
        }

        return count;
    }

    public static string GetServerStatus(LogEntry[] entries)
    {
        bool hasError = false;

        for (int i = 0; i < entries.Length; i++)
        {
            if (entries[i].Level == "Fatal" && entries[i].Category == "Server")
            {
                return "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
            }

            if (entries[i].Level == "Error" || entries[i].Level == "Fatal")
            {
                hasError = true;
            }
        }

        if (hasError)
        {
            return "Есть ошибки: требуется проверка";
        }

        return "Сервер работает штатно";
    }

    private static void PrintEntries(LogEntry[] entries)
    {
        Console.WriteLine("Найдено записей: " + entries.Length);

        int limit = entries.Length;

        if (limit > 5)
        {
            limit = 5;
        }

        for (int i = 0; i < limit; i++)
        {
            Console.WriteLine(entries[i].Timestamp.ToString("yyyy-MM-dd HH:mm:ss")
                + " [" + entries[i].Level + "][" + entries[i].Category + "] "
                + entries[i].Message);
        }
    }
}
