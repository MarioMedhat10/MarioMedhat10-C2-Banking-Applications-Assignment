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

// ATM Services
decimal balance = 15000m;
bool continueSession = true;

while (continueSession)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance");
    Console.WriteLine("2. Withdraw Cash");
    Console.WriteLine("3. Deposit Cash");
    Console.WriteLine("4. Exit");
    Console.Write("Choose: ");

    string choice = Console.ReadLine() ?? "";

    if (choice == "1")
    {
        Console.WriteLine($"Current balance: {balance:F2} EGP");
    }
    else if (choice == "2")
    {
        Console.WriteLine("Withdrawal functionality will be added later.");
    }
    else if (choice == "3")
    {
        Console.WriteLine("Deposit functionality will be added later.");
    }
    else if (choice == "4")
    {
        continueSession = false;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please choose 1, 2, 3, or 4.");
    }
}
