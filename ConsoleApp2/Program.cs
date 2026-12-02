//mikhahim ba vared kardan saat kar be hoghogh
//khales, meghdar maliyat va hoghogh daryafti
//beresim(hoghogh be dollar ast)
//hoghogh beyn 100 dolar va 200  dolar 5darsad va balaye
//200 0.09 az200 dolar va 0.05 az 100 dolar maliat darad
try
{
    Console.Clear();
    Console.ForegroundColor=ConsoleColor.White;
    Console.Beep(1000,100);
    Console.Write("saatekar: ");
    Console.ForegroundColor = ConsoleColor.Red;
    var saatekar = Convert.ToDouble(Console.ReadLine());
    var hoghoghkhales = saatekar * 3.5;
    Console.ForegroundColor=ConsoleColor.DarkCyan;
    Console.Beep(2000,100);
    Console.WriteLine($"hoghoghkhales:{hoghoghkhales} ");
    var maliyat=0.0;
    if (hoghoghkhales<100)
    {   maliyat=0;
    }
    if(hoghoghkhales>=100&&hoghoghkhales<200)
    {   maliyat=(hoghoghkhales-100)*0.05;}
    if(hoghoghkhales>=200)
    {maliyat=100*0.05+(hoghoghkhales-200)*0.09;}
    var hoghoghdaryafti = hoghoghkhales - maliyat;
    Console.ForegroundColor = ConsoleColor.Blue;
    Console.Beep(3000,100);
    Console.WriteLine($"maliyat: {maliyat} dollar");
    Console.ForegroundColor=ConsoleColor.Green;
    Console.Beep(4000,100);
    Console.WriteLine($"hoghogh daryafti: {hoghoghdaryafti} dollar");
}
catch(FormatException)
{
    Console.WriteLine("lotfan adad vared kon");
}
catch(OverflowException)
{
    Console.WriteLine("in time kari kharej az tavane ye fard ast");
}
catch
{
    Console.WriteLine("😊not found😊");
}
finally
{   await Task.Delay(1000);
    Console.ForegroundColor=ConsoleColor.Yellow;
    Console.Beep(600,200);
    Console.Beep(800,200);
    Console.Beep(1000,400);
    Console.WriteLine("hame chi Ali pish raft!");
    }
