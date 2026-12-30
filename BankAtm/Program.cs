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

decimal balance = 15000m;
bool continueSession = true;
int available200Notes = 20;
int available100Notes = 30;

// Withdrawal rules
const decimal minWithdraw = 100m;
const decimal maxWithdraw = 5_000m;
const decimal dailyWithdrawLimit = 10_000m;
const decimal withdrawAmountStep = 100m;
decimal totalWithdrawn = 0m;

// ATM Services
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
        Console.Write("Amount to withdraw: ");
        string withdrawalInput = Console.ReadLine() ?? "";

        decimal availableAtmCash = available200Notes * twoHundredNoteValue + available100Notes * hundredNoteValue;

        if (!decimal.TryParse(withdrawalInput, out decimal amount))
        {
            Console.WriteLine("Withdrawal rejected: enter a valid amount.");
        }
        else if (amount < minWithdraw)
        {
            Console.WriteLine($"Withdrawal rejected: minimum withdrawal is {minWithdraw} EGP.");
        }
        else if (amount > maxWithdraw)
        {
            Console.WriteLine($"Withdrawal rejected: maximum withdrawal is {maxWithdraw} EGP.");
        }
        else if (amount % withdrawAmountStep != 0)
        {
            Console.WriteLine($"Withdrawal rejected: amount must be a multiple of {withdrawAmountStep} EGP.");
        }
        else if (amount > balance)
        {
            Console.WriteLine("Withdrawal rejected: not enough balance.");
        }
        else if (amount > dailyWithdrawLimit - totalWithdrawn)
        {
            Console.WriteLine("Withdrawal rejected: daily limit exceeded.");
        }
        else if (amount > availableAtmCash)
        {
            Console.WriteLine($"Withdrawal rejected: only {availableAtmCash:F2} EGP is left in the ATM.");
        }
        else
        {
            // Calculate the 200-first note combination before changing the balance or ATM inventory.
            int notes200ToGive = Math.Min((int)(amount / 200m), available200Notes);
            decimal remainder = amount - notes200ToGive * 200m;
            int notes100ToGive = (int)(remainder / 100m);

            if (notes100ToGive > available100Notes)
            {
                Console.WriteLine("Withdrawal rejected: ATM cannot give the exact amount.");
            }
            else
            {
                balance -= amount;
                totalWithdrawn += amount;
                available200Notes -= notes200ToGive;
                available100Notes -= notes100ToGive;

                Console.WriteLine("Withdrawal successful.");
                Console.WriteLine($"Please take your cash: {notes200ToGive} x 200 EGP, {notes100ToGive} x 100 EGP.");
            }
        }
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
