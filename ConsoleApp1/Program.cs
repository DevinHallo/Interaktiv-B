using System.Runtime.CompilerServices;


Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.BackgroundColor = ConsoleColor.Black;
Console.WriteLine("Du står på ett berg och behöver ta dig ner säkert.");
Console.WriteLine("Vid dig finns det en skyllt /");
Console.WriteLine("Du ser 2 vägar som leder någonstans, antingen höger som verkar fridfull, eller höger som verkar farlig.");
Console.WriteLine("Vilken väg väljer du? (vänster/höger)");

string choice = Console.ReadLine().ToLower();

if (choice == "vänster")
{
    Console.WriteLine("Du gick vänster och trodde du valde rätt väg men du gick in i en fälla täckt med löv.");
}

if (choice == "höger")

{
    Console.WriteLine("Du gick höger och valde rätt, du trodde de var en hemsk väg men visade sig vara underbar.");

    

}
Console.ReadLine();
