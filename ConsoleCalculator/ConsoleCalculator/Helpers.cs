using ConsoleCalculator.Models;

namespace ConsoleCalculator;

public class Helpers
{
    static List<Games> games = new List<Games>();
    public static string GetName()
    {
        Console.WriteLine("Пожалуйста введите ваше имя:");
        var username = Console.ReadLine();

        while(string.IsNullOrEmpty(username)) {
            Console.WriteLine("Имя не может быть пустым!");
            username = Console.ReadLine();
        }

        return username;
    }

    public static void GameResults(string message)
    {
        var gamesToPrint = games.Where(g => g.Date >= new DateTime(2025, 08, 06)).OrderBy(x => x.Score);

        Console.WriteLine(message);
        if (games.Any())
        {
            Console.WriteLine("----------------------------");
            foreach (var game in gamesToPrint)
            {

                Console.WriteLine($"{game.Date} - {game.Type}: {game.Score}pts");
            }
            Console.WriteLine("----------------------------");
        }
        else
        {
            Console.WriteLine("Пусто! Сыграйте хотябы одну игру.\n");
        }
    }

    public static string ValidateResults(string result)
    {
        while (string.IsNullOrEmpty(result) || !Int32.TryParse(result, out _))
        {
            Console.WriteLine("Нужно ввести число. Попробуй еще раз");
            result = Console.ReadLine();
        }
        return result;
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

    public static void AddToHistory(int score, GameType gameType)
    {
        games.Add(new Games
        {
            Date = DateTime.Now,
            Score = score,
            Type = gameType
        });
    }
}
