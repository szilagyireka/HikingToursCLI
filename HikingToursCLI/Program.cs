using HikingToursCLI;

const string Filepath = "..\\..\\..\\data\\tours.csv";
List<Tour> tours = new();
using StreamReader sr=new StreamReader(Filepath);
_=sr.ReadLine();
while(!sr.EndOfStream) tours.Add(new(sr.ReadLine()!));
Console.WriteLine(tours);

//1
var count=tours.Count();

//2
var sum = tours.Sum(t => t.Number);

//3
var maxby=tours.MaxBy(t => t.Km);