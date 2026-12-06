int[] artifact = {104, 208, 315, 104, 421, 512, 208, 630};
int artifactId = -1;
int artifactInput = 0;
int artifactAmount = 0;

while (true)
{
    Console.WriteLine("Podaj ID artefaktu:");
    if (int.TryParse(Console.ReadLine(), out artifactInput))
    {
        break;
    }
    else
    {
        Console.WriteLine("Podaj poprawną liczbę.");
    }
}

for (int artifactCurrent = 0; artifactCurrent < artifact.Length; artifactCurrent++)
{
    if (artifact[artifactCurrent] == artifactInput)
    {
        if (artifactId == -1)
        {
            Console.WriteLine("Artefakt znaleziono!");
            Console.WriteLine($"ID pierwszego artefaktu w rzędzie: {artifactCurrent}");
            artifactId = artifactCurrent;
        }
        artifactAmount++;
    }
}

if (artifactId == -1)
{
        Console.WriteLine("Artefaktu nie znaleziono");
}
else
{
    Console.WriteLine($"Liczba artefaktów: {artifactAmount}");
}