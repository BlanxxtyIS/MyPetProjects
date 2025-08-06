namespace ConsoleCalculator;

public class GameEngine
{

    public void AdditionGame(string message)
    {
        var score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine(message);

            var random = new Random();
            int firstNumber = random.Next(1, 9);
            int secondNumber = random.Next(1, 9);

            Console.WriteLine("-----------------------");
            Console.WriteLine($"{firstNumber} + {secondNumber}");
            var result = Console.ReadLine();

            if (int.Parse(result) == (firstNumber + secondNumber))
            {
                score++;
                Console.WriteLine("Верно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Неверно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
        }
        Console.WriteLine($"Игра пройдена, ваш результат: {score}");

        Helpers.AddToHistory(score, "AdditionGame");
    }

    public void Substraction(string message)
    {
        var score = 0;

        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine(message);

            var random = new Random();

            int firstNumber = random.Next(1, 9);
            int secondNumber = random.Next(1, 9);

            Console.WriteLine("-----------------------");
            Console.WriteLine($"{firstNumber} - {secondNumber}");
            var result = Console.ReadLine();

            if (int.Parse(result) == (firstNumber - secondNumber))
            {
                score++;
                Console.WriteLine("Верно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Неверно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
        }
        Console.WriteLine($"Игра пройдена, ваш результат: {score}");

        Helpers.AddToHistory(score, "Substraction");
    }

    public void Multiplication(string message)
    {
        var score = 0;
        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine(message);

            var random = new Random();
            var firstNumber = random.Next(1, 9);
            var secondNumber = random.Next(1, 9);

            Console.WriteLine($"{firstNumber} * {secondNumber}");
            var result = Console.ReadLine();

            if (int.Parse(result) == (firstNumber * secondNumber))
            {
                score++;
                Console.WriteLine("Верно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Неверно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
        }
        Console.WriteLine($"Игра пройдена, ваш результат: {score}");

        Helpers.AddToHistory(score, "Multiplication");
    }

    public void Division(string message)
    {
        var score = 0;
        for (int i = 0; i < 5; i++)
        {
            Console.Clear();
            Console.WriteLine(message);
            var divisionNumbers = Helpers.GetDivisionNumbers();
            var firstNumber = divisionNumbers[0];
            var secondNumber = divisionNumbers[1];

            Console.WriteLine($"{firstNumber} / {secondNumber}");
            var result = Console.ReadLine();

            if (int.Parse(result) == (firstNumber / secondNumber))
            {
                Console.WriteLine("Верно! Нажмите чтобы продолжить.");
                score++;
                Console.ReadLine();
            }
            else
            {
                Console.WriteLine("Неверно! Нажмите чтобы продолжить.");
                Console.ReadLine();
            }
        }
        Console.WriteLine($"Игра пройдена, ваш результат: {score}");

        Helpers.AddToHistory(score, "Division");
    }
}
