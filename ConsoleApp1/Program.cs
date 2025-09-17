using System.Runtime.CompilerServices;


Console.ForegroundColor = ConsoleColor.DarkCyan;
Console.BackgroundColor = ConsoleColor.Black;
Console.WriteLine("Du står på ett berg och behöver ta dig ner säkert.");
Console.WriteLine("Vid dig finns det en skyllt /");
Console.WriteLine("Du ser 2 vägar som leder någonstans, antingen höger som verkar fridfull, eller höger som verkar farlig.");
Console.WriteLine("Vilken väg väljer du? (vänster/höger)");

string choice = "";

while (choice != "vänster" && choice != "höger")
{
    choice = Console.ReadLine().ToLower();
    if (choice != "vänster" && choice != "höger") {
        Console.WriteLine( "Höger eller vänster, dumhuvve");
    }
}

if (choice == "vänster")
{
    Console.WriteLine("Du gick vänster och trodde du valde rätt väg men du gick in i en fälla täckt med löv.");
}

if (choice == "höger")

{
    Console.WriteLine("Du gick höger och valde rätt, du trodde de var en hemsk väg men visade sig vara underbar.");
    Console.WriteLine("Nu kan du välja att använda dig av ett hjälpmedel antingen en bil eller sparkcykel.");
    Console.WriteLine("Bil eller sparkcykel?");

    string choice2 = Console.ReadLine().ToLower();
    if (choice2 == "bil")
    {
        Console.WriteLine("Du valde bilen och åkte 10 meter sen fallerade bilen och däcken flög av.");
    }
    ;

    if (choice2 == "sparkcykel")
    {
        Console.WriteLine("Du valde sparkcykeln och åkte ner för resten av berget utan problem. Bra jobbat.");
    }
    
}
Console.ReadLine();
