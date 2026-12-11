using GameReplay;

internal static class Program
{
    private static void Main()
    {
        GameSession session = new GameSession("world.txt", "interactions.txt");

        ReplayScreen.Run(session);
    }
}
