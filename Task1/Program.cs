class Program
{
    static void Main(string[] args)
    {
        // Create object with account number and initial balance
        BankAccount acc = new BankAccount("ACC12345", 5000);

        Console.WriteLine("Account Number: " + acc.AccountNumber);
        Console.WriteLine("Initial Balance: " + acc.Balance);

        // Deposit
        acc.Deposit(1500);

        // Withdraw
        acc.Withdraw(1000);

        // Print remaining balance
        Console.WriteLine("Remaining Balance: " + acc.Balance);

        Console.ReadLine();
    }
}
