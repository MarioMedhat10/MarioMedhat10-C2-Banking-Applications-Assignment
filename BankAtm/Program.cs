// Customer authentication
bool authenticated = false;
int attemptsLeft = 3;

while (attemptsLeft > 0 && !authenticated)
{
    Console.Write("Enter PIN: ");
    string input = Console.ReadLine() ?? "";

    if (input == "1234")
    {
        authenticated = true;
        Console.WriteLine("Access granted.");
    }
    else
    {
        attemptsLeft--;
        Console.WriteLine($"Wrong PIN. Attempts left: {attemptsLeft}");
    }
}

if (!authenticated)
{
    Console.WriteLine("Access blocked.");
    return;
}
