using System;
using System.IO;

public static class Program
{
    public static void Main()
    {
        string[] lines = File.ReadAllLines("event_server.log");

        string report = BuildReport(lines);

        Console.WriteLine(report);
    }

    public static string BuildReport(string[] lines)
    {
        bool isEventRunning = false;

        DateTime eventDate = DateTime.MinValue;
        string winner = "";
        int points = 0;
        string item = "";
        int consolation = 0;
        int warnings = 0;
        int errors = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i];

            if (line.Contains("Событие началось: Восстание Ледяного Пламени"))
            {
                isEventRunning = true;
                eventDate = DateTime.Parse(line.Substring(0, 10));
            }

            if (isEventRunning)
            {
                if (line.Contains("[Warning]"))
                {
                    warnings++;
                }

                if (line.Contains("[Error]"))
                {
                    errors++;
                }

                if (line.Contains("объявлены победителями события"))
                {
                    int start = line.IndexOf("] ") + 2;
                    int end = line.IndexOf(" объявлены победителями");
                    winner = line.Substring(start, end - start);
                }

                if (line.Contains("ивентовый предмет: "))
                {
                    int start = line.IndexOf("ивентовый предмет: ") + "ивентовый предмет: ".Length;
                    item = line.Substring(start);
                }

                if (line.Contains("утешительную награду: "))
                {
                    int start = line.IndexOf("утешительную награду: ") + "утешительную награду: ".Length;
                    string tail = line.Substring(start);
                    consolation = int.Parse(tail.Substring(0, tail.IndexOf(" ")));
                }

                if (line.Contains(" очков события") && !line.Contains("утешительную"))
                {
                    int start = line.IndexOf("получили ") + "получили ".Length;
                    int end = line.IndexOf(" очков", start);
                    points = int.Parse(line.Substring(start, end - start));
                }
            }

            if (line.Contains("Событие \"Восстание Ледяного Пламени\" закрыто"))
            {
                isEventRunning = false;
            }
        }

        string report = "# Итоги события: Восстание Ледяного Пламени\n\n";
        report += "Дата: " + eventDate.ToString("dd.MM.yyyy") + "\n";
        report += "Победитель: " + winner + "\n";
        report += "Очки победителя: " + points + "\n";
        report += "Ивентовый предмет: " + item + "\n";
        report += "Утешительная награда Железных волков: " + consolation + " очков\n";
        report += "Предупреждений во время события: " + warnings + "\n";
        report += "Ошибок во время события: " + errors;

        return report;
    }
}
