//mikhahim 3 adad begirim va be bozorgtarin
//adad beresim
Console.Clear();
Console.ForegroundColor = ConsoleColor.Yellow;
Console.Beep(2000, 200);
Console.Write("number1: ");
var number1 = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Magenta;
Console.Beep(3000, 100);
Console.Write("number2: ");
var number2 = Convert.ToInt32(Console.ReadLine());
Console.ForegroundColor = ConsoleColor.Blue;
Console.Beep(4000, 100);
Console.Write("number3: ");
var number3 = Convert.ToInt32(Console.ReadLine());
var max = number1;
if (number2 >= max)
{ max = number2; }
if (number3 >= max)
{ max = number3; }
Console.ForegroundColor=ConsoleColor.DarkGreen;
Console.Beep(600,200);
Console.Beep(800,200);
Console.Beep(1000,400);
Console.WriteLine($"max: {max}");

