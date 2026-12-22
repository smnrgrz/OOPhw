using System.Globalization;

namespace BankAccountApp;

public class InsufficientBalanceException : Exception
{
    public InsufficientBalanceException(string message) : base(message) { }
}

public record Transaction(DateTime Timestamp, string Type, decimal Amount);

public class Account
{
    private readonly List<Transaction> _transactions = new();

    public string Owner { get; }
    public decimal Balance { get; private set; }
    public DateTime OpenedOn { get; }

    public IReadOnlyList<Transaction> Transactions => _transactions;

    public Account(string owner, decimal initialBalance = 0m, DateTime? openedOn = null)
    {
        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException("Owner cannot be empty.", nameof(owner));
        if (initialBalance < 0)
            throw new ArgumentOutOfRangeException(nameof(initialBalance), "Initial balance cannot be negative.");

        Owner = owner.Trim();
        Balance = initialBalance;
        OpenedOn = openedOn ?? DateTime.Now;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Deposit amount must be greater than zero.");

        Balance += amount;
        _transactions.Add(new Transaction(DateTime.Now, "Deposit", amount));
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentOutOfRangeException(nameof(amount), "Withdrawal amount must be greater than zero.");

        if (amount > Balance)
            throw new InsufficientBalanceException($"Insufficient balance. Current balance: {Balance:F2}");

        Balance -= amount;
        _transactions.Add(new Transaction(DateTime.Now, "Withdraw", amount));
    }

    public TimeSpan OpenDuration => DateTime.Now - OpenedOn;
}

internal static class Program
{
    private static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        var account = new Account("Ada Yilmaz", initialBalance: 100m);

        while (true)
        {
            Console.WriteLine("\n--- Menu ---");
            Console.WriteLine("1 Deposit");
            Console.WriteLine("2 Withdraw");
            Console.WriteLine("3 Statement");
            Console.WriteLine("0 Exit");
            Console.Write("Choice: ");

            string? choice = Console.ReadLine()?.Trim();

            switch (choice)
            {
                case "1":
                    HandleAmountOperation("Deposit amount: ", amount => account.Deposit(amount));
                    break;

                case "2":
                    HandleAmountOperation("Withdraw amount: ", amount => account.Withdraw(amount));
                    break;

                case "3":
                    PrintStatement(account);
                    break;

                case "0":
                    Console.WriteLine("Exiting...");
                    return;

                default:
                    Console.WriteLine("Invalid choice. Please enter 0, 1, 2, or 3.");
                    break;
            }
        }
    }

    private static void HandleAmountOperation(string prompt, Action<decimal> action)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!decimal.TryParse(input, NumberStyles.Number, CultureInfo.CurrentCulture, out decimal amount) &&
            !decimal.TryParse(input, NumberStyles.Number, CultureInfo.InvariantCulture, out amount))
        {
            Console.WriteLine("Invalid amount. Please enter a numeric value.");
            return;
        }

        try
        {
            action(amount);
            Console.WriteLine("Transaction completed.");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (InsufficientBalanceException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static void PrintStatement(Account account)
    {
        Console.WriteLine("\n=== Statement ===");
        Console.WriteLine($"Owner      : {account.Owner}");
        Console.WriteLine($"Opened On  : {account.OpenedOn:dd.MM.yyyy HH:mm}");
        Console.WriteLine($"Open Days  : {account.OpenDuration.Days} days (Total: {account.OpenDuration.TotalDays:F1} days)");
        Console.WriteLine($"Balance    : {account.Balance:F2}");
        Console.WriteLine("Transactions:");

        if (account.Transactions.Count == 0)
        {
            Console.WriteLine("  No transactions found.");
            return;
        }

        foreach (var transaction in account.Transactions)
        {
            Console.WriteLine($"  {transaction.Timestamp:dd.MM.yyyy HH:mm} | {transaction.Type,-8} | {transaction.Amount:F2}");
        }
    }
}