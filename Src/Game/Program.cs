using Vultaik;

internal static class Program
{
    public static void Main()
    {
        GameWindow window = new GameWindow();

        while (window.IsRunning)
        {
            window.PumpMessages();
            Console.WriteLine("Game is running...");
        }
    }
}
