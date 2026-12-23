using System;
using System.Collections.Generic;

class BankAccount
{
    public long accountNumber;
    public string accountHolderName = "";
    public decimal balance;
    public string accountType = "";
    public int age;
    public char gender;
    public bool isActive;
    public string pin = "1234";

    public static string bankName = "ABC Bank";
    public static int totalAccounts = 0;
    public static int totalTransactions = 0;

    public const decimal MINIMUM_BALANCE = 500;
    public const decimal MAXIMUM_WITHDRAWAL = 25000;

    public readonly DateTime accountCreatedDate = DateTime.Now;

    public List<string> transactions = new List<string>();

    public BankAccount()
    {
        totalAccounts++;
    }

    public void CreateAccount()
    {
        accountNumber = GenerateAccountNumber();

        Console.WriteLine("\n--- CREATE BANK ACCOUNT ---");

        Console.Write("Enter Account Holder Name: ");
        accountHolderName = Console.ReadLine() ?? "";

        Console.Write("Enter Age: ");
        age = Program.ReadInt();

        Console.Write("Enter Gender (M/F): ");
        gender = Program.ReadChar();

        Console.WriteLine("\nSelect Account Type:");
        Console.WriteLine("1. Savings Account");
        Console.WriteLine("2. Current Account");
        Console.WriteLine("3. Salary Account");

        Console.Write("Enter Choice: ");
        int choice = Program.ReadInt();

        switch (choice)
        {
            case 1:
                accountType = "Savings";
                break;

            case 2:
                accountType = "Current";
                break;

            case 3:
                accountType = "Salary";
                break;

            default:
                accountType = "Savings";
                Console.WriteLine("Invalid choice. Default Savings selected.");
                break;
        }

        Console.Write("Enter Initial Deposit (Minimum Rs.500): ");
        decimal initialDeposit = Program.ReadDecimal();

        if (initialDeposit >= MINIMUM_BALANCE)
        {
            balance = initialDeposit;
        }
        else
        {
            balance = MINIMUM_BALANCE;
            Console.WriteLine("Minimum balance Rs.500 applied.");
        }

        Console.Write("Set Account PIN: ");
        pin = Console.ReadLine() ?? "1234";

        isActive = true;

        Console.WriteLine("\nAccount Created Successfully!");
        Console.WriteLine("Account Number: " + accountNumber);
        Console.WriteLine("Account Holder: " + accountHolderName);
        Console.WriteLine("Account Type: " + accountType);
        Console.WriteLine("Balance: Rs." + balance);
    }

    public bool VerifyPin()
    {
        int attempts = 0;

        while (attempts < 3)
        {
            Console.Write("Enter PIN: ");
            string enteredPin = Console.ReadLine() ?? "";

            if (enteredPin == pin)
            {
                Console.WriteLine("PIN Verified Successfully!");
                return true;
            }
            else
            {
                attempts++;
                Console.WriteLine("Incorrect PIN. Attempts left: " + (3 - attempts));
            }
        }

        Console.WriteLine("Account Temporarily Locked");
        return false;
    }

    public void Deposit(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
            return;
        }

        if (amount > 0)
        {
            decimal previousBalance = balance;

            UpdateBalance(ref balance, amount);

            AddTransaction("Deposit", amount);

            Console.WriteLine("\nDeposit Successful!");
            Console.WriteLine("Previous Balance: Rs." + previousBalance);
            Console.WriteLine("Deposit Amount: Rs." + amount);
            Console.WriteLine("Updated Balance: Rs." + balance);
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than zero.");
        }
    }

    public void Withdraw(decimal amount)
    {
        if (!isActive)
        {
            Console.WriteLine("Account is inactive.");
        }
        else
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdrawal amount must be positive.");
            }
            else
            {
                if (amount > MAXIMUM_WITHDRAWAL)
                {
                    Console.WriteLine("Maximum withdrawal limit is Rs.25000.");
                }
                else
                {
                    if (amount > balance)
                    {
                        Console.WriteLine("Insufficient balance.");
                    }
                    else
                    {
                        if (balance - amount < MINIMUM_BALANCE)
                        {
                            Console.WriteLine("Minimum balance Rs.500 must be maintained.");
                        }
                        else
                        {
                            decimal previousBalance = balance;

                            UpdateBalance(ref balance, -amount);

                            AddTransaction("Withdrawal", amount);

                            Console.WriteLine("\nWithdrawal Successful!");
                            Console.WriteLine("Previous Balance: Rs." + previousBalance);
                            Console.WriteLine("Withdrawn Amount: Rs." + amount);
                            Console.WriteLine("Remaining Balance: Rs." + balance);
                        }
                    }
                }
            }
        }
    }

    public decimal CheckBalance()
    {
        return balance;
    }

    public void DisplayAccountDetails()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("BANK ACCOUNT DETAILS");
        Console.WriteLine("====================================");

        Console.WriteLine("Bank Name         : " + bankName);
        Console.WriteLine("Account Number    : " + accountNumber);
        Console.WriteLine("Account Holder    : " + accountHolderName);
        Console.WriteLine("Account Type      : " + accountType);
        Console.WriteLine("Balance           : Rs." + balance);
        Console.WriteLine("Age               : " + age);
        Console.WriteLine("Gender            : " + gender);
        Console.WriteLine("Account Status    : " + (isActive ? "Active" : "Inactive"));
        Console.WriteLine("Created Date      : " + accountCreatedDate.ToShortDateString());
        Console.WriteLine("Customer Category : " + GetCustomerCategory());
    }

    public void DisplayTransactions()
    {
        Console.WriteLine("\n--- TRANSACTION HISTORY ---");

        if (transactions.Count == 0)
        {
            Console.WriteLine("No transactions available.");
            return;
        }

        foreach (string transaction in transactions)
        {
            Console.WriteLine(transaction);
        }
    }

    public void CalculateInterest()
    {
        decimal rate = accountType switch
        {
            "Savings" => 4.0m,
            "Current" => 0.0m,
            "Salary" => 3.5m,
            _ => 0.0m
        };

        decimal interest = CalculateAnnualInterest(balance, rate);

        Console.WriteLine("\nAccount Type: " + accountType);
        Console.WriteLine("Interest Rate: " + rate + "%");
        Console.WriteLine("Annual Interest: Rs." + interest);
        Console.WriteLine("Original Balance: Rs." + balance);

        decimal projectedBalance = balance;

        Console.WriteLine("\n--- 5 YEAR COMPOUND INTEREST PROJECTION ---");

        for (int year = 1; year <= 5; year++)
        {
            projectedBalance += CalculateAnnualInterest(projectedBalance, rate);
            Console.WriteLine("Year " + year + " Balance: Rs." + projectedBalance);
        }
    }

    public string GetCustomerCategory()
    {
        if (balance >= 100000)
        {
            return "Platinum";
        }
        else if (balance >= 50000)
        {
            return "Gold";
        }
        else if (balance >= 10000)
        {
            return "Silver";
        }
        else
        {
            return "Regular";
        }
    }

    public void AddTransaction(string type, decimal amount)
    {
        totalTransactions++;

        string transaction =
            "Transaction ID: " + totalTransactions +
            " | Type: " + type +
            " | Amount: Rs." + amount +
            " | Date: " + DateTime.Now +
            " | Remaining Balance: Rs." + balance;

        transactions.Add(transaction);
    }

    public void TransferAmount(BankAccount receiver, decimal amount)
    {
        if (!isActive || !receiver.isActive)
        {
            Console.WriteLine("Both accounts must be active.");
            return;
        }

        if (amount <= 0)
        {
            Console.WriteLine("Transfer amount must be greater than zero.");
            return;
        }

        if (receiver.accountNumber == accountNumber)
        {
            Console.WriteLine("Cannot transfer to the same account.");
            return;
        }

        if (balance - amount < MINIMUM_BALANCE)
        {
            Console.WriteLine("Insufficient balance. Minimum Rs.500 must remain.");
            return;
        }

        UpdateBalance(ref balance, -amount);
        UpdateBalance(ref receiver.balance, amount);

        AddTransaction("Transfer Sent to " + receiver.accountNumber, amount);
        receiver.AddTransaction("Transfer Received from " + accountNumber, amount);

        Console.WriteLine("\nTransfer Successful!");
        Console.WriteLine("Transferred Amount: Rs." + amount);
        Console.WriteLine("Sender Balance: Rs." + balance);
        Console.WriteLine("Receiver Balance: Rs." + receiver.balance);
    }

    public static void DisplayBankName()
    {
        Console.WriteLine("Bank Name: " + bankName);
    }

    public static void DisplayBankStatistics()
    {
        Console.WriteLine("\n--- BANK STATISTICS ---");
        Console.WriteLine("Bank Name: " + bankName);
        Console.WriteLine("Total Accounts: " + totalAccounts);
        Console.WriteLine("Total Transactions: " + totalTransactions);
    }

    public static bool ValidateAccountNumber(long number)
    {
        return number > 0;
    }

    public static long GenerateAccountNumber()
    {
        return DateTime.Now.Ticks % 10000000000;
    }

    public static decimal CalculateAnnualInterest(decimal amount, decimal rate)
    {
        decimal interest = amount * rate / 100;
        return interest;
    }

    public static void UpdateBalance(ref decimal currentBalance, decimal amount)
    {
        currentBalance += amount;
    }

    public static void CalculateLoanDetails(
        decimal loanAmount,
        decimal annualInterestRate,
        int years,
        out decimal totalInterest,
        out decimal totalRepayment,
        out decimal monthlyInstallment)
    {
        totalInterest = loanAmount * annualInterestRate * years / 100;
        totalRepayment = loanAmount + totalInterest;

        if (years > 0)
        {
            monthlyInstallment = totalRepayment / (years * 12);
        }
        else
        {
            monthlyInstallment = 0;
        }
    }
}

class Program
{
    static List<BankAccount> accounts = new List<BankAccount>();

    static void Main()
    {
        BankAccount.DisplayBankName();

        BankAccount account1 = new BankAccount();
        BankAccount account2 = new BankAccount();

        Console.WriteLine("\nCreate First Account:");
        account1.CreateAccount();
        accounts.Add(account1);

        Console.WriteLine("\nCreate Second Account:");
        account2.CreateAccount();
        accounts.Add(account2);

        Console.WriteLine("\nTwo BankAccount objects created.");
        Console.WriteLine("Instance variables are separate.");
        Console.WriteLine("Static variables are shared.");

        bool exit = false;

        do
        {
            DisplayMenu();

            Console.Write("Enter your choice: ");
            int choice = ReadInt();

            switch (choice)
            {
                case 1:
                    CreateNewAccount();
                    break;

                case 2:
                    DepositOperation();
                    break;

                case 3:
                    WithdrawOperation();
                    break;

                case 4:
                    CheckBalanceOperation();
                    break;

                case 5:
                    DisplayAccountOperation();
                    break;

                case 6:
                    DisplayTransactionOperation();
                    break;

                case 7:
                    CalculateInterestOperation();
                    break;

                case 8:
                    TransferOperation();
                    break;

                case 9:
                    BankAccount.DisplayBankStatistics();
                    break;

                case 10:
                    CalculateLoanOperation();
                    break;

                case 11:
                    DemonstrateRead();
                    break;

                case 12:
                    Console.Clear();
                    break;

                case 13:
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid menu option. Please try again.");
                    break;
            }

            if (!exit)
            {
                Console.WriteLine("\nPress any key to continue...");
                Console.ReadKey();
            }

        } while (!exit);

        Console.WriteLine("\nThank you for using Banking Management System!");
    }

    static void DisplayMenu()
    {
        Console.WriteLine("\n====================================");
        Console.WriteLine("BANKING MANAGEMENT SYSTEM");
        Console.WriteLine("====================================");
        Console.WriteLine("1. Create Bank Account");
        Console.WriteLine("2. Deposit Amount");
        Console.WriteLine("3. Withdraw Amount");
        Console.WriteLine("4. Check Balance");
        Console.WriteLine("5. Display Account Details");
        Console.WriteLine("6. Display Transaction History");
        Console.WriteLine("7. Calculate Interest");
        Console.WriteLine("8. Transfer Amount");
        Console.WriteLine("9. Display Bank Statistics");
        Console.WriteLine("10. Calculate Loan Details");
        Console.WriteLine("11. Demonstrate Console.Read()");
        Console.WriteLine("12. Clear Console");
        Console.WriteLine("13. Exit");
        Console.WriteLine("====================================");
    }

    static void CreateNewAccount()
    {
        BankAccount account = new BankAccount();
        account.CreateAccount();
        accounts.Add(account);
    }

    static BankAccount? FindAccount(long number)
    {
        foreach (BankAccount account in accounts)
        {
            if (account.accountNumber == number)
            {
                return account;
            }
        }

        return null;
    }

    static BankAccount? SelectAccount(string prompt = "Enter Account Number: ")
    {
        Console.Write(prompt);
        long number = ReadLong();

        if (!BankAccount.ValidateAccountNumber(number))
        {
            Console.WriteLine("Invalid account number.");
            return null;
        }

        BankAccount? account = FindAccount(number);

        if (account == null)
        {
            Console.WriteLine("Account not found.");
            return null;
        }

        if (!account.VerifyPin())
        {
            return null;
        }

        return account;
    }

    static void DepositOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        Console.Write("Enter Deposit Amount: ");
        decimal amount = ReadDecimal();

        account.Deposit(amount);

        Console.WriteLine("\n--- MULTIPLE DEPOSIT DEMO ---");

        decimal[] depositAmounts = { 100, -50, 200, 0, 300 };

        foreach (decimal deposit in depositAmounts)
        {
            if (deposit <= 0)
            {
                Console.WriteLine("Skipping invalid deposit: " + deposit);
                continue;
            }

            Console.WriteLine("Valid sample amount: Rs." + deposit);
        }
    }

    static void WithdrawOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        Console.Write("Enter Withdrawal Amount: ");
        decimal amount = ReadDecimal();

        account.Withdraw(amount);
    }

    static void CheckBalanceOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        Console.WriteLine("Current Balance: Rs." + account.CheckBalance());
        Console.WriteLine("Customer Category: " + account.GetCustomerCategory());
    }

    static void DisplayAccountOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        account.DisplayAccountDetails();
    }

    static void DisplayTransactionOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        account.DisplayTransactions();
    }

    static void CalculateInterestOperation()
    {
        BankAccount? account = SelectAccount();

        if (account == null)
        {
            return;
        }

        account.CalculateInterest();
    }

    static void TransferOperation()
    {
        BankAccount? sender = SelectAccount("Enter Sender Account Number: ");

        if (sender == null)
        {
            return;
        }

        Console.Write("Enter Receiver Account Number: ");
        long receiverNumber = ReadLong();

        BankAccount? receiver = FindAccount(receiverNumber);

        if (receiver == null)
        {
            Console.WriteLine("Receiver account not found.");
            return;
        }

        Console.Write("Enter Transfer Amount: ");
        decimal amount = ReadDecimal();

        sender.TransferAmount(receiver, amount);
    }

    static void CalculateLoanOperation()
    {
        Console.Write("Enter Loan Amount: ");
        decimal loanAmount = ReadDecimal();

        Console.Write("Enter Annual Interest Rate (%): ");
        decimal rate = ReadDecimal();

        Console.Write("Enter Loan Duration (Years): ");
        int years = ReadInt();

        BankAccount.CalculateLoanDetails(
            loanAmount,
            rate,
            years,
            out decimal interest,
            out decimal repayment,
            out decimal installment);

        Console.WriteLine("\n--- LOAN DETAILS ---");
        Console.WriteLine("Loan Amount: Rs." + loanAmount);
        Console.WriteLine("Total Interest: Rs." + interest);
        Console.WriteLine("Total Repayment: Rs." + repayment);
        Console.WriteLine("Monthly Installment: Rs." + installment);
    }

    static void DemonstrateRead()
    {
        Console.Write("Enter one character: ");

        int characterValue = Console.Read();

        Console.WriteLine("\nCharacter integer value: " + characterValue);

        while (Console.Read() != '\n')
        {
        }
    }

    public static int ReadInt()
    {
        int value;

        while (!int.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid integer. Enter again: ");
        }

        return value;
    }

    public static long ReadLong()
    {
        long value;

        while (!long.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid number. Enter again: ");
        }

        return value;
    }

    public static decimal ReadDecimal()
    {
        decimal value;

        while (!decimal.TryParse(Console.ReadLine(), out value))
        {
            Console.Write("Invalid amount. Enter again: ");
        }

        return value;
    }

    public static char ReadChar()
    {
        string input = Console.ReadLine() ?? "";

        if (input.Length > 0)
        {
            return char.ToUpper(input[0]);
        }

        return 'U';
    }
}