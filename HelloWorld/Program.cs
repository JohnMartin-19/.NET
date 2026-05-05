Console.WriteLine("Enter your name:");
var name = Console.ReadLine();
var currentDate = DateTime.Now;
Console.WriteLine($"Hello, {name}! Today's date is {currentDate.ToShortDateString()}.");
Console.WriteLine("Press any key to exit...");
Console.ReadKey(true);