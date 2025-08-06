namespace ConsoleCalculator;

public class Menu
{
    GameEngine engine = new();
    DateTime date = DateTime.UtcNow;
    public void ShowMenu(string? username)
    {
        var userChoice = "";
        while (userChoice != "Q")
        {
            Console.Clear();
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
                    engine.AdditionGame("Игра на сложение:");
                    break;
                case "S":
                    engine.Substraction("Игра на вычитание:");
                    break;
                case "M":
                    engine.Multiplication("Игра на умножение:");
                    break;
                case "D":
                    engine.Division("Игра на деление:");
                    break;
                case "V":
                    Helpers.GameResults("История игр:");
                    break;
                case "Q":
                    Console.WriteLine("Выход");
                    break;
                default:
                    Console.WriteLine("Error");
                    break;
            }
        }
    }
}
