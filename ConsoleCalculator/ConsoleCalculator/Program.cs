using ConsoleCalculator;

string? username = GetName();
var date = DateTime.UtcNow;

var menu = new Menu();

menu.ShowMenu(username);

Console.ReadLine();

string? GetName()
{
    Console.WriteLine("Пожалуйста введите ваше имя:");
    var username = Console.ReadLine();
    return username;
}