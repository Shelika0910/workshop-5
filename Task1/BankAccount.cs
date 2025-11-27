public class BankAccount
{
    // Private fields
    private string accountNumber;
    private double balance;

    // Public property (read-only)
    public string AccountNumber
    {
        get { return accountNumber; }
    }

    // Public property with private set (balance cannot be 0 or negative)
    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value <= 0)
            {
                Console.WriteLine("Balance cannot be zero or negative.");
            }
            else
            {
                balance = value;
            }
        }
    }

    // Constructor
    public BankAccount(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        Balance = initialBalance;     // uses property validation
    }

    // Deposit method
    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
            return;
        }

        balance += amount;
        Console.WriteLine($"Deposited: {amount}");
    }

    // Withdraw method
    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than zero.");
            return;
        }

        if (amount > balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }

        balance -= amount;
        Console.WriteLine($"Withdrawn: {amount}");
    }
}
