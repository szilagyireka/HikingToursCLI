using HikingToursCLI;

const string Filepath = "..\\..\\..\\data\\tours.csv";
List<Tour> tours = new();
using StreamReader sr=new StreamReader(Filepath);
_=sr.ReadLine();
while(!sr.EndOfStream) tours.Add(new(sr.ReadLine()!));
Console.WriteLine(tours);

//1
Console.WriteLine("Túrák száma:"+tours.Count+"db");

//2
var sum = tours.Sum(t => t.Number);
Console.WriteLine($"Összes résztvevő: {sum}");

//3
var maxby=tours.MaxBy(t => t.Km);
Console.WriteLine($"A lghosszabb túra: \n {maxby}");

//4
var avg = tours.Average(t => t.Km);
Console.WriteLine($"Az átlagos táv: {avg:0.00}");

//5
bool vane = tours.Any(t => t.Number > 3);
if (vane)
{
    Console.WriteLine("Volt olyan túra,amin 30 főnél többen vettek részt.");
}
else
{
    Console.WriteLine("Nem volt olyan túra, amelyen 30 főnél többen vettek részt.");
}


//6
Console.WriteLine("A legfeljebb 10 km-es túrák:");
var maxkm = tours
    .OrderByDescending(t => t.Km);
foreach (var t in tours)
{
    Console.WriteLine($"{t.Name}:{t.Km}");
}

//7
//Console.WriteLine("hegységenként a túrák száma:");
//var mnumber = tours
//    .GroupBy(t => t.Mountain)
//    .OrderByDescending(t => t.)

//8
Console.WriteLine("Hegységenként résztvevők száma:");
var mnumb = tours
    .GroupBy(t => t.Mountain);
    
foreach (var t in mnumb)
{
    Console.WriteLine($"{t.GroupBy(t => t.Mountain)}:{t.Sum(t=> t.Number)} fő");
}