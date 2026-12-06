List<string> bag = new List<string>
{
    "Miecz",
    "Mikstura",
    "Mapa",
};

foreach (string item in bag)
{
    Console.WriteLine(item);
}

Console.WriteLine($"Liczba przedmiotów: {bag.Count}");

while (true)
{
    Console.WriteLine("Podaj przedmiot do dodania:");
    string itemNew = Console.ReadLine()!;
    if (string.IsNullOrWhiteSpace(itemNew))
    {
        Console.WriteLine("Podaj poprawną nazwę.");
        continue;
    }
    else
    {
        bag.Add(itemNew);
        break;
    }
}

while (true)
{
    Console.WriteLine("Podaj przedmiot do usunięcia:");
    string itemNew = Console.ReadLine()!;
    if (string.IsNullOrWhiteSpace(itemNew))
    {
        Console.WriteLine("Podaj poprawną nazwę.");
        continue;
    }
    if (!bag.Contains(itemNew))
    {
        Console.WriteLine("W plecaku nie ma takiego przedmiotu.");

    }
    else
    {
        Console.WriteLine();
        bag.Remove(itemNew);
        break;
    }
}

foreach (string item in bag)
{
    Console.WriteLine(item);
}

Console.WriteLine($"Liczba przedmiotów: {bag.Count}");