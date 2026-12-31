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

const decimal openingBalance = 15_000m;
decimal balance = openingBalance;
bool continueSession = true;
int available200Notes = 20;
int available100Notes = 30;
const decimal hundredNoteValue = 100m;
const decimal twoHundredNoteValue = 200m;

// Withdrawal rules
const decimal minWithdraw = 100m;
const decimal maxWithdraw = 5_000m;
const decimal dailyWithdrawLimit = 10_000m;
const decimal withdrawAmountStep = 100m;
decimal totalWithdrawn = 0m;

// Deposit rules
const decimal maxDepositPerTransaction = 20_000m;
decimal totalDeposited = 0m;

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
            int notes200ToGive = Math.Min((int)(amount / twoHundredNoteValue), available200Notes);
            decimal remainder = amount - notes200ToGive * twoHundredNoteValue;
            int notes100ToGive = (int)(remainder / hundredNoteValue);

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
                Console.WriteLine($"Please take your cash: {notes200ToGive} x {twoHundredNoteValue} EGP, {notes100ToGive} x {hundredNoteValue} EGP.");
            }
        }
    }
    else if (choice == "3")
    {
        Console.Write("How many banknotes do you have? ");
        string banknoteCountInput = Console.ReadLine() ?? "";

        if (!int.TryParse(banknoteCountInput, out int banknoteCount) || banknoteCount < 0)
        {
            Console.WriteLine("Invalid number of banknotes.");
        }
        else
        {
            decimal depositAmount = 0m;
            int accepted100Notes = 0;
            int accepted200Notes = 0;
            bool stopDeposit = false;

            for (int noteNumber = 1; noteNumber <= banknoteCount && !stopDeposit; noteNumber++)
            {
                Console.Write($"Enter banknote {noteNumber} value: ");
                string banknoteInput = Console.ReadLine() ?? "";

                if (!decimal.TryParse(banknoteInput, out decimal banknoteValue) ||
                    (banknoteValue != hundredNoteValue && banknoteValue != twoHundredNoteValue))
                {
                    Console.WriteLine($"Banknote rejected: only {hundredNoteValue} and {twoHundredNoteValue} EGP notes are accepted.");
                }
                else if (depositAmount + banknoteValue > maxDepositPerTransaction)
                {
                    Console.WriteLine($"Deposit stopped: maximum deposit is {maxDepositPerTransaction:F2} EGP.");
                    stopDeposit = true;
                }
                else
                {
                    depositAmount += banknoteValue;

                    if (banknoteValue == hundredNoteValue)
                    {
                        accepted100Notes++;
                    }
                    else
                    {
                        accepted200Notes++;
                    }
                }
            }

            if (depositAmount == 0m)
            {
                Console.WriteLine("No deposit was made.");
            }
            else
            {
                Console.WriteLine($"Accepted deposit: {depositAmount:F2} EGP");
                balance += depositAmount;
                totalDeposited += depositAmount;
                available100Notes += accepted100Notes;
                available200Notes += accepted200Notes;
            }
        }
    }
    else if (choice == "4")
    {
        string balanceStatus;

        if (balance > openingBalance)
        {
            balanceStatus = "Increased";
        }
        else if (balance < openingBalance)
        {
            balanceStatus = "Decreased";
        }
        else
        {
            balanceStatus = "Unchanged";
        }

        Console.WriteLine();
        Console.WriteLine("===== SESSION SUMMARY =====");
        Console.WriteLine($"Opening balance : {openingBalance:F2} EGP");
        Console.WriteLine($"Total withdrawn : {totalWithdrawn:F2} EGP");
        Console.WriteLine($"Total deposited : {totalDeposited:F2} EGP");
        Console.WriteLine($"Final balance   : {balance:F2} EGP");
        Console.WriteLine($"Balance status  : {balanceStatus}");

        continueSession = false;
    }
    else
    {
        Console.WriteLine("Invalid choice. Please choose 1, 2, 3, or 4.");
    }
}
