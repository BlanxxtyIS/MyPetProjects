using ConsoleCalculator;

var menu = new Menu();

string username = Helpers.GetName();
var date = DateTime.UtcNow;

menu.ShowMenu(username);

Console.ReadLine();
