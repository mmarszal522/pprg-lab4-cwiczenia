int[] artifact = {104, 208, 315, 421, 512, 630, 745, 890, 950};
int first = 0;
int last = artifact.Length;
int middle = 0;
int artifactId = 0;

while (true)
{
    Console.WriteLine("Podaj ID artefaktu:");
    if (int.TryParse(Console.ReadLine(), out artifactId))
    {
        break;
    }
    else
    {
        Console.WriteLine("Podaj poprawną liczbę.");
    }
}

while (first <= last)
{
    middle = (first + last) / 2;
    if (artifact[middle] == artifactId)
    {
        Console.WriteLine($"Artefakt znaleziony z ID: {middle}");
        break;
    }
    else if (artifact[middle] < artifactId)
    {
        first = middle++;
    }
    else
    {
        last = middle--;
    }
    if (first == last)
    {
        Console.WriteLine("Nie znaleziono.");
        break;
    }
}