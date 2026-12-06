int[] goldEachTurn = {5, 12, 0, 8, 15};
int goldTotal = 0;
int bigMoney = 0;

Console.WriteLine($"Ilość turn: {goldEachTurn.Length}");

for (int turn = 0; turn < goldEachTurn.Length; turn++)
{
    Console.WriteLine($"Tura {turn + 1}: {goldEachTurn[turn]} sztuk złota");
}

foreach (int turn in goldEachTurn)
{
    goldTotal += turn;
}
Console.WriteLine($"Ilość złota ogółem: {goldTotal}");

Console.WriteLine($"Średnia ilość złota na turę: {(double) goldTotal / goldEachTurn.Length}");

foreach (int turn in goldEachTurn)
{
    if (turn >= 10)
    {
        bigMoney++;
    }
}
Console.WriteLine($"Ilość tur z wynikiem powyżej 10: {bigMoney}");

for (int turn = goldEachTurn.Length - 1; turn >= 0; turn--)
{
    Console.WriteLine($"Tura {turn + 1}: {goldEachTurn[turn]} sztuk złota");
}