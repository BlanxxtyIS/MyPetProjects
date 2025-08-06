namespace ConsoleCalculator;

public class Helpers
{
    static List<string> games = new List<string>();

    public static void GameResults(string message)
    {
        Console.WriteLine(message);
        if (games.Any())
        {
            Console.WriteLine("----------------------------");
            foreach (var game in games)
            {

                Console.WriteLine(game);
            }
            Console.WriteLine("----------------------------");
        }
        else
        {
            Console.WriteLine("Пусто! Сыграйте хотябы одну игру.\n");
        }
    }
    public static int[] GetDivisionNumbers()
    {
        var random = new Random();
        var firstNumber = random.Next(1, 99);
        var secondNumber = random.Next(1, 99);

        while (firstNumber % secondNumber != 0)
        {
            firstNumber = random.Next(1, 99);
            secondNumber = random.Next(1, 99);
        }

        var result = new int[]
        { firstNumber, secondNumber };


        return result;
    }

    public static void AddToHistory(int score, string gameType)
    {
        games.Add($"{DateTime.Now} - {gameType}: Score = {score}");
    }
}
