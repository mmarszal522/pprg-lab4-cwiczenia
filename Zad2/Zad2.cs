Dictionary<string, int> prices = new Dictionary<string, int>
{
    {"Miecz", 100},
    {"Tarcza", 75},
    {"Mikstura", 20},
};
string newItem;
int newPrice = 0;

foreach (KeyValuePair<string, int> item in prices)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}

while (true)
{
    Console.WriteLine("Podaj nazwę nowego przedmiotu:");
    newItem = Console.ReadLine()!;
    if (string.IsNullOrWhiteSpace(newItem))
    {
        Console.WriteLine("Podaj poprawną nazwę.");
    }
    else if (prices.ContainsKey(newItem))
    {
        Console.WriteLine("Przedmiot już istnieje.");
    }
    else
    {
        break;
    }
}
while (true)
{
    Console.WriteLine("Podaj cenę nowego przedmiotu:");
    if (int.TryParse(Console.ReadLine(), out newPrice))
    {
        if (newPrice <= 0)
        {
            Console.WriteLine("Podaj liczbę dodatnią.");
        }
        else
        {
            break;
        }
    }
    else
    {
        Console.WriteLine("Podaj poprawną liczbę.");
    }
}
prices.Add(newItem, newPrice);

while (true)
{
    Console.WriteLine("Podaj nazwę przedmiotu:");
    string itemSearch = Console.ReadLine()!;
    if (string.IsNullOrWhiteSpace(itemSearch))
    {
        Console.WriteLine("Podaj poprawną nazwę.");
        continue;
    }
    if (prices.ContainsKey(itemSearch))
    {
        Console.WriteLine($"{itemSearch}: {prices[itemSearch]}");
        break;
    }
    else
    {
        Console.WriteLine("Nie ma takiego przedmiotu.");
    }
}

foreach (KeyValuePair<string, int> item in prices)
{
    Console.WriteLine($"{item.Key}: {item.Value}");
}
