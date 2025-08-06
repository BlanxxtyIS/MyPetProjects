namespace ConsoleCalculator.Models;

public class Games
{
    public DateTime Date { get; set; }
    public int Score { get; set; }
    public GameType Type { get; set; }
}

public enum GameType
{
    Addition,
    Substraction,
    Multiplication,
    Division
}