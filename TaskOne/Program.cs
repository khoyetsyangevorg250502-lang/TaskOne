// See https://aka.ms/new-console-template for more information
using TaskOne;

string filePath = "dataset.txt";

// ✅ Throw exception if file not found
if (!File.Exists(filePath))
{
    throw new FileNotFoundException("dataset.txt file not found.");
}

// 1. Read the file into string input
string input = File.ReadAllText(filePath);

var lines = input.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries);

List<Person> people = new List<Person>();

foreach (var line in lines)
{
    var parts = line.Split(',');
    string name = parts[0].Trim();
    int age = int.Parse(parts[1].Trim());

    people.Add(new Person(name, age));
}

// 2. Calculate average, highest, and lowest ages
double averageAge = people.Average(p => p.Age);

var highest = people.OrderByDescending(p => p.Age).First();

var lowest = people.OrderBy(p => p.Age).First();

// 3. Store result in string output
string output =
    $"Average: {Math.Round(averageAge)}{Environment.NewLine}" +

    $"Highest: {highest.Name} ({highest.Age}){Environment.NewLine}" +

    $"Lowest: {lowest.Name} ({lowest.Age})";

string outputPath = Path.Combine(Directory.GetParent(Environment.CurrentDirectory).Parent.Parent.FullName, "results.txt");
File.WriteAllText(outputPath, output);
// Write to results.txt

Console.WriteLine("Results have been written to results.txt. and displayed below");

Console.WriteLine(output);
