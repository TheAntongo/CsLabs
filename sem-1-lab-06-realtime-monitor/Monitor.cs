using System;

public static class Monitor
{
    public const int HistorySize = 20;

    public static void AddValue(int[] values, int value)
    {
        for (int i = 0; i < values.Length - 1; i++)
        {
            values[i] = values[i + 1];
        }

        values[values.Length - 1] = value;
    }

    public static string RenderGraph(int[] values)
    {
        int value = values[values.Length - 1];
        int filled = (int)Math.Round(value / 5.0);

        if (filled < 0)
        {
            filled = 0;
        }

        if (filled > HistorySize)
        {
            filled = HistorySize;
        }

        string graph = "";

        for (int i = 0; i < HistorySize; i++)
        {
            if (i < filled)
            {
                graph += "#";
            }
            else
            {
                graph += ".";
            }
        }

        return graph;
    }
}
