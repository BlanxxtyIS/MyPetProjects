string? username = GetName();
var date = DateTime.UtcNow;
var games = new List<string>();

Menu(username, date);

Console.ReadLine();

string? GetName()
{
    Console.WriteLine("Пожалуйста введите ваше имя:");
    var username = Console.ReadLine();
    return username;
}

void Menu(string? username, DateTime date)
{
    var userChoice = "";
    while (userChoice != "Q")
    {
        Console.WriteLine("---------------------------------------");
        Console.WriteLine($"Привет, {username.ToUpper()}. Сегодня {date.DayOfWeek}. Я заполняю пробелы и читаю документацию с 0.\n");
        Console.WriteLine($@"Сыграем игру? Выбери:
A - Addition
S - Substraction
M - Multiplication
D - Division
V - View Results
Q - Quit the program");
        Console.WriteLine("---------------------------------------");

        userChoice = Console.ReadLine().Trim().ToUpper();

        switch (userChoice)
        {
            case "A":
                AdditionGame("Игра на сложение:");
                break;
            case "S":
                Substraction("Игра на вычитание:");
                break;
            case "M":
                Multiplication("Выбрали M");
                break;
            case "D":
                Division("Игра на деление:");
                break;
            case "V":
                GameResults("История игр:");
                break;
            case "Q":
                Quit("Выход");
                break;
            default:
                Console.WriteLine("Error");
                break;
        }
    }
}

void AdditionGame(string message)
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

    AddToHistory(score, "AdditionGame");
}

void Substraction(string message)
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

    AddToHistory(score, "Substraction");
}

void Multiplication(string message)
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

    games.Add($"{DateTime.Now} - Multiplication: Score = {score}");
    AddToHistory(score, "Multiplication");
}

void Division(string message)
{
    var score = 0;
    for (int i = 0; i < 5; i++)
    {
        Console.Clear();
        Console.WriteLine(message);
        var divisionNumbers = GetDivisionNumbers();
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

    AddToHistory(score, "Division");
}

void Quit(string message)
{
    Console.WriteLine(message);
}

int[] GetDivisionNumbers()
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

void GameResults(string message)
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

void AddToHistory(int score, string gameType)
{
    games.Add($"{DateTime.Now} - {gameType}: Score = {score}");
}