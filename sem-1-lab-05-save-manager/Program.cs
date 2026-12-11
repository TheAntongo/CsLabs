using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

public static class Program
{
    public static void Main()
    {
        Directory.CreateDirectory("saves");
        Directory.CreateDirectory("backups");

        List<SaveEntry> entries = LoadIndex("index.json");

        if (entries == null)
        {
            return;
        }

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1 - Показать список сохранений");
            Console.WriteLine("2 - Посмотреть данные сохранения");
            Console.WriteLine("3 - Изменить данные персонажа");
            Console.WriteLine("4 - Создать резервную копию");
            Console.WriteLine("5 - Восстановить резервную копию");
            Console.WriteLine("6 - Удалить сохранение");
            Console.WriteLine("7 - Выйти");
            Console.Write("> ");

            string choice = Console.ReadLine();

            if (choice == "7")
            {
                break;
            }

            if (choice == "1")
            {
                ShowList(entries);
            }
            else if (choice == "2")
            {
                SaveEntry entry = AskEntry(entries);

                if (entry != null)
                {
                    SaveData save = LoadSave("saves", entry);

                    if (save != null)
                    {
                        PrintSave(entry, save);
                    }
                }
            }
            else if (choice == "3")
            {
                SaveEntry entry = AskEntry(entries);

                if (entry != null)
                {
                    EditSave(entry, entries);
                }
            }
            else if (choice == "4")
            {
                SaveEntry entry = AskEntry(entries);

                if (entry != null)
                {
                    CreateBackup("saves", "backups", entry);
                    Console.WriteLine("Копия создана.");
                }
            }
            else if (choice == "5")
            {
                SaveEntry entry = AskEntry(entries);

                if (entry != null)
                {
                    RestoreBackup("saves", "backups", entry);
                }
            }
            else if (choice == "6")
            {
                SaveEntry entry = AskEntry(entries);

                if (entry != null)
                {
                    DeleteSave("saves", "index.json", entries, entry);
                }
            }
            else
            {
                Console.WriteLine("Такой команды нет.");
            }
        }
    }

    public static List<SaveEntry> LoadIndex(string indexPath)
    {
        if (!File.Exists(indexPath))
        {
            Console.WriteLine("Файл индекса не найден.");
            return null;
        }

        try
        {
            string json = File.ReadAllText(indexPath);
            return JsonConvert.DeserializeObject<List<SaveEntry>>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Не удалось прочитать индекс.");
            return null;
        }
    }

    public static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(path))
        {
            Console.WriteLine("Файл сохранения не найден: " + path);
            return null;
        }

        try
        {
            string json = File.ReadAllText(path);
            return JsonConvert.DeserializeObject<SaveData>(json);
        }
        catch (JsonException)
        {
            Console.WriteLine("Не удалось прочитать файл " + path);
            return null;
        }
    }

    public static void PrintSave(SaveEntry entry, SaveData save)
    {
        Console.WriteLine();
        Console.WriteLine("Сохранение : " + entry.Name);
        Console.WriteLine("Персонаж   : " + save.Character);
        Console.WriteLine("Карта      : " + save.Map);
        Console.WriteLine("Координаты : X=" + save.Position.X + ", Y=" + save.Position.Y);
        Console.WriteLine("Здоровье   : " + save.Health);
        Console.WriteLine("Инвентарь  : " + string.Join(", ", save.Inventory));
    }

    public static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            if (entries[i].Name.ToLower() == name.ToLower())
            {
                return entries[i];
            }
        }

        return null;
    }

    public static void SaveGame(string savesDirectory, SaveEntry entry, SaveData save)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);
        string json = JsonConvert.SerializeObject(save, Formatting.Indented);

        File.WriteAllText(path, json);
    }

    public static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        JsonSerializerSettings settings = new JsonSerializerSettings();
        settings.Formatting = Formatting.Indented;
        settings.DateFormatString = "yyyy-MM-ddTHH:mm:ss";

        File.WriteAllText(indexPath, JsonConvert.SerializeObject(entries, settings));
    }

    public static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string source = Path.Combine(savesDirectory, entry.FileName);
        string target = Path.Combine(backupsDirectory, entry.FileName);

        File.Copy(source, target, true);
    }

    public static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        string source = Path.Combine(backupsDirectory, entry.FileName);
        string target = Path.Combine(savesDirectory, entry.FileName);

        if (!File.Exists(source))
        {
            Console.WriteLine("Резервной копии нет.");
            return;
        }

        File.Copy(source, target, true);
        Console.WriteLine("Сохранение восстановлено.");
    }

    public static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        string path = Path.Combine(savesDirectory, entry.FileName);

        if (File.Exists(path))
        {
            File.Delete(path);
        }

        entries.Remove(entry);
        SaveIndex(indexPath, entries);

        Console.WriteLine("Сохранение удалено.");
    }

    private static void ShowList(List<SaveEntry> entries)
    {
        for (int i = 0; i < entries.Count; i++)
        {
            Console.WriteLine(entries[i].Name + " - " + entries[i].FileName
                + " - " + entries[i].UpdatedAt.ToString("dd.MM.yyyy HH:mm:ss"));
        }
    }

    private static SaveEntry AskEntry(List<SaveEntry> entries)
    {
        Console.Write("Введите имя сохранения: ");
        SaveEntry entry = FindByName(entries, Console.ReadLine());

        if (entry == null)
        {
            Console.WriteLine("Сохранение не найдено.");
        }

        return entry;
    }

    private static void EditSave(SaveEntry entry, List<SaveEntry> entries)
    {
        SaveData save = LoadSave("saves", entry);

        if (save == null)
        {
            return;
        }

        Console.WriteLine("Пустое поле означает, что значение не меняется.");

        Console.Write("Карта (" + save.Map + "): ");
        string map = Console.ReadLine();

        if (map != "")
        {
            save.Map = map;
        }

        save.Position.X = AskNumber("X (" + save.Position.X + "): ", save.Position.X);
        save.Position.Y = AskNumber("Y (" + save.Position.Y + "): ", save.Position.Y);
        save.Health = AskNumber("Здоровье (" + save.Health + "): ", save.Health);

        Console.Write("Инвентарь через запятую (" + string.Join(", ", save.Inventory) + "): ");
        string items = Console.ReadLine();

        if (items != "")
        {
            save.Inventory = new List<string>();
            string[] parts = items.Split(',');

            for (int i = 0; i < parts.Length; i++)
            {
                save.Inventory.Add(parts[i].Trim());
            }
        }

        SaveGame("saves", entry, save);

        entry.UpdatedAt = DateTime.Now;
        SaveIndex("index.json", entries);

        Console.WriteLine("Сохранение изменено.");
    }

    private static int AskNumber(string question, int oldValue)
    {
        Console.Write(question);
        string text = Console.ReadLine();

        if (text == "")
        {
            return oldValue;
        }

        return int.Parse(text);
    }
}
