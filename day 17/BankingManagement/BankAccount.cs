using System;
using System.Collections.Generic;

namespace BankingManagement
{
    public class BankAccount
    {
        // Instance variables
        public long accountNumber;
        public string accountHolderName;
        public decimal balance;
        public string accountType;
        public int age;
        public char gender;
        public bool isActive;
        private int pin;
        private List<Transaction> transactions;

        // Static variables
        public static string bankName = "ABC Bank";
        public static int totalAccounts = 0;
        public static int totalTransactions = 0;

        // Constants
        public const decimal MINIMUM_BALANCE = 500m;
        public const decimal MAXIMUM_WITHDRAWAL = 25000m;

        // Readonly field initialized with current date
        public readonly DateTime accountCreatedDate;

        public BankAccount()
        {
            accountCreatedDate = DateTime.Now;
            accountHolderName = string.Empty;
            accountType = "Savings Account";
            transactions = new List<Transaction>();
        }

        // Instance Method 1: CreateAccount()
        public void CreateAccount(long generatedAccountNumber)
        {
            accountNumber = generatedAccountNumber;

            Console.Write("Enter Account Holder Name: ");
            string? nameInput = Console.ReadLine();
            while (string.IsNullOrWhiteSpace(nameInput))
            {
                Console.Write("Name cannot be empty. Enter Account Holder Name: ");
                nameInput = Console.ReadLine();
            }
            accountHolderName = nameInput.Trim();

            Console.Write("Enter Age: ");
            int parsedAge;
            while (!int.TryParse(Console.ReadLine(), out parsedAge) || parsedAge < 18 || parsedAge > 120)
            {
                Console.Write("Invalid age. Enter valid Age (18 - 120): ");
            }
            age = parsedAge;

            Console.Write("Enter Gender (M/F/O): ");
            int charCode = Console.Read();
            Console.ReadLine(); // consume trailing newline
            char enteredGender = char.ToUpper((char)charCode);
            Console.WriteLine($"Recorded Gender Character: '{enteredGender}' (ASCII Value: {charCode})");
            gender = (enteredGender == 'M' || enteredGender == 'F' || enteredGender == 'O') ? enteredGender : 'O';

            // switch Statement for Account Type selection
            Console.WriteLine("\nSelect Account Type:");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.WriteLine("3. Salary Account");
            Console.Write("Enter choice (1-3): ");
            int typeChoice;
            int.TryParse(Console.ReadLine(), out typeChoice);

            switch (typeChoice)
            {
                case 1:
                    accountType = "Savings Account";
                    break;
                case 2:
                    accountType = "Current Account";
                    break;
                case 3:
                    accountType = "Salary Account";
                    break;
                default:
                    Console.WriteLine("Invalid choice. Defaulting to Savings Account.");
                    accountType = "Savings Account";
                    break;
            }

            Console.Write($"Enter Initial Deposit Amount (Minimum Rs. {MINIMUM_BALANCE}): ");
            decimal initialDeposit;
            while (!decimal.TryParse(Console.ReadLine(), out initialDeposit) || initialDeposit < MINIMUM_BALANCE)
            {
                Console.Write($"Initial deposit must be at least Rs. {MINIMUM_BALANCE}. Enter amount: ");
            }
            balance = initialDeposit;

            Console.Write("Set a 4-digit Account PIN: ");
            int enteredPin;
            while (!int.TryParse(Console.ReadLine(), out enteredPin) || enteredPin < 1000 || enteredPin > 9999)
            {
                Console.Write("PIN must be a 4-digit number (1000 - 9999). Enter PIN: ");
            }
            pin = enteredPin;

            isActive = true;
            totalAccounts++;

            RecordTransaction("Initial Deposit", initialDeposit);
            Console.WriteLine($"\nAccount created successfully! Your Account Number is: {accountNumber}");
        }

        // while Loop + break statement for PIN Verification (max 3 attempts)
        public bool VerifyPin()
        {
            if (!isActive)
            {
                Console.WriteLine("Warning: This account is inactive/locked.");
                return false;
            }

            int attempts = 0;
            const int maxAttempts = 3;

            while (attempts < maxAttempts)
            {
                Console.Write($"Enter 4-digit PIN (Attempt {attempts + 1} of {maxAttempts}): ");
                if (int.TryParse(Console.ReadLine(), out int enteredPin) && enteredPin == pin)
                {
                    Console.WriteLine("PIN Verified Successfully!");
                    break;
                }

                attempts++;
                if (attempts < maxAttempts)
                {
                    Console.WriteLine("Incorrect PIN. Please try again.");
                }
                else
                {
                    isActive = false;
                    Console.WriteLine("Account Temporarily Locked due to 3 failed attempts.");
                    return false;
                }
            }

            return true;
        }

        // Instance Method 2: Deposit(amount) using if & if-else statements
        public void Deposit(decimal amount)
        {
            // if statement checking active status
            if (!isActive)
            {
                Console.WriteLine("Warning: Account is inactive. Cannot perform deposit.");
                return;
            }

            // if-else statement checking amount > 0
            if (amount > 0)
            {
                decimal previousBalance = balance;
                UpdateBalance(ref balance, amount);
                RecordTransaction("Deposit", amount);

                Console.WriteLine("\n==================================== TRANSACTION DETAILS");
                Console.WriteLine($"Transaction Type : Deposit");
                Console.WriteLine($"Deposit Amount   : Rs. {amount}");
                Console.WriteLine($"Previous Balance : Rs. {previousBalance}");
                Console.WriteLine($"Updated Balance  : Rs. {balance}");
                Console.WriteLine("Transaction Completed Successfully!");
            }
            else
            {
                Console.WriteLine("Error: Deposit amount must be greater than Rs. 0.");
            }
        }

        // Batch deposit demonstrating continue statement
        public void DepositMultiple(decimal[] amounts)
        {
            if (!isActive)
            {
                Console.WriteLine("Warning: Account is inactive. Cannot perform batch deposit.");
                return;
            }

            foreach (decimal amt in amounts)
            {
                if (amt <= 0)
                {
                    Console.WriteLine($"Skipping invalid deposit amount: Rs. {amt}");
                    continue;
                }

                Deposit(amt);
            }
        }

        // Instance Method 3: Withdraw(amount) using Nested if-else statement
        public void Withdraw(decimal amount)
        {
            if (isActive)
            {
                if (amount > 0)
                {
                    if (amount <= MAXIMUM_WITHDRAWAL)
                    {
                        if (amount <= balance)
                        {
                            if (balance - amount >= MINIMUM_BALANCE)
                            {
                                decimal previousBalance = balance;
                                balance -= amount;
                                RecordTransaction("Withdrawal", amount);

                                Console.WriteLine("\n==================================== TRANSACTION DETAILS");
                                Console.WriteLine($"Transaction Type : Withdrawal");
                                Console.WriteLine($"Withdraw Amount  : Rs. {amount}");
                                Console.WriteLine($"Previous Balance : Rs. {previousBalance}");
                                Console.WriteLine($"Updated Balance  : Rs. {balance}");
                                Console.WriteLine("Transaction Completed Successfully!");
                            }
                            else
                            {
                                Console.WriteLine($"Error: Minimum balance of Rs. {MINIMUM_BALANCE} must be maintained after withdrawal.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Error: Insufficient account balance.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Error: Withdrawal amount exceeds maximum limit of Rs. {MAXIMUM_WITHDRAWAL}.");
                    }
                }
                else
                {
                    Console.WriteLine("Error: Withdrawal amount must be greater than Rs. 0.");
                }
            }
            else
            {
                Console.WriteLine("Warning: Account is inactive. Withdrawal not permitted.");
            }
        }

        // Instance Method 4: CheckBalance()
        public decimal CheckBalance()
        {
            return balance;
        }

        // Instance Method 5: DisplayAccountDetails()
        public void DisplayAccountDetails()
        {
            Console.WriteLine("\n==================================== BANK ACCOUNT DETAILS");
            Console.WriteLine($"Bank Name       : {bankName}");
            Console.WriteLine($"Account Number  : {accountNumber}");
            Console.WriteLine($"Account Holder  : {accountHolderName}");
            Console.WriteLine($"Age / Gender    : {age} / {gender}");
            Console.WriteLine($"Account Type    : {accountType}");
            Console.WriteLine($"Balance         : Rs. {balance}");
            Console.WriteLine($"Account Status  : {(isActive ? "Active" : "Inactive")}");
            Console.WriteLine($"Customer Type   : {GetCustomerCategory()}");
            Console.WriteLine($"Created Date    : {accountCreatedDate:dd-MM-yyyy}");
        }

        // Instance Method 6: DisplayTransactions() using foreach loop
        public void DisplayTransactions()
        {
            Console.WriteLine($"\n==================================== TRANSACTION HISTORY ({accountNumber})");
            if (transactions.Count == 0)
            {
                Console.WriteLine("No successful transactions found for this account.");
                return;
            }

            foreach (Transaction tx in transactions)
            {
                Console.WriteLine(
                    $"ID: {tx.TransactionId} | Type: {tx.TransactionType} | Amount: Rs. {tx.TransactionAmount} | " +
                    $"Date: {tx.TransactionDateTime:dd-MM-yyyy HH:mm:ss} | Remaining Balance: Rs. {tx.RemainingBalance}");
            }
        }

        // Instance Method 7: CalculateInterest() using switch expression + for loop
        public decimal CalculateInterest()
        {
            // switch expression for annual interest rate
            decimal interestRate = accountType switch
            {
                "Savings Account" => 4.0m,
                "Current Account" => 0.0m,
                "Salary Account" => 3.5m,
                _ => 0.0m
            };

            // Pass by value demonstration
            decimal annualInterest = CalculateAnnualInterest(balance, interestRate);

            Console.WriteLine($"\nAccount Type         : {accountType}");
            Console.WriteLine($"Annual Interest Rate : {interestRate}%");
            Console.WriteLine($"Balance              : Rs. {balance}");
            Console.WriteLine($"Interest Amount      : Rs. {annualInterest}");
            Console.WriteLine($"Original Balance     : Rs. {balance} (Unchanged - Pass by Value)");

            // for loop: 5-year compound interest projection
            Console.WriteLine("\n5-Year Projected Balance (Annual Compound Interest):");
            decimal projectedBalance = balance;
            for (int year = 1; year <= 5; year++)
            {
                projectedBalance += (projectedBalance * interestRate) / 100m;
                Console.WriteLine($"Year {year} : Rs. {projectedBalance:F2}");
            }

            return annualInterest;
        }

        // Instance Method 8: GetCustomerCategory() using else-if ladder
        public string GetCustomerCategory()
        {
            if (balance >= 100000m)
            {
                return "Platinum";
            }
            else if (balance >= 50000m)
            {
                return "Gold";
            }
            else if (balance >= 10000m)
            {
                return "Silver";
            }
            else
            {
                return "Regular";
            }
        }

        // Fund Transfer Method
        public void TransferAmount(BankAccount receiver, decimal transferAmount)
        {
            if (receiver == null)
            {
                Console.WriteLine("Failure: Receiver account not found.");
                return;
            }

            if (receiver.accountNumber == this.accountNumber)
            {
                Console.WriteLine("Failure: Cannot transfer funds to the same account.");
                return;
            }

            if (!this.isActive || !receiver.isActive)
            {
                Console.WriteLine("Failure: Both sender and receiver accounts must be active.");
                return;
            }

            if (transferAmount <= 0)
            {
                Console.WriteLine("Failure: Transfer amount must be greater than Rs. 0.");
                return;
            }

            if (this.balance - transferAmount < MINIMUM_BALANCE)
            {
                Console.WriteLine($"Failure: Insufficient funds. Minimum balance of Rs. {MINIMUM_BALANCE} must remain.");
                return;
            }

            decimal senderPrev = this.balance;
            this.balance -= transferAmount;
            receiver.balance += transferAmount;

            this.RecordTransaction($"Transfer (To {receiver.accountNumber})", transferAmount);
            receiver.RecordTransaction($"Transfer (From {this.accountNumber})", transferAmount);

            Console.WriteLine("\n==================================== FUND TRANSFER RECEIPT");
            Console.WriteLine($"Sender Account   : {this.accountNumber} ({this.accountHolderName})");
            Console.WriteLine($"Receiver Account : {receiver.accountNumber} ({receiver.accountHolderName})");
            Console.WriteLine($"Transfer Amount  : Rs. {transferAmount}");
            Console.WriteLine($"Previous Balance : Rs. {senderPrev}");
            Console.WriteLine($"Updated Balance  : Rs. {this.balance}");
            Console.WriteLine("Fund Transfer Completed Successfully!");
        }

        private void RecordTransaction(string type, decimal amount)
        {
            totalTransactions++;
            string txId = $"TXN-{1000 + totalTransactions}";
            transactions.Add(new Transaction(txId, type, amount, DateTime.Now, balance));
        }

        // ==================== PARAMETER PASSING METHODS ====================

        // 1. Pass by Value
        public static decimal CalculateAnnualInterest(decimal currentBalance, decimal interestRate)
        {
            decimal interest = (currentBalance * interestRate) / 100m;
            currentBalance += interest; // modifies local copy only
            return interest;
        }

        // 2. ref Parameter
        public static void UpdateBalance(ref decimal currentBalance, decimal transactionAmount)
        {
            Console.WriteLine($"[UpdateBalance] Original Balance: Rs. {currentBalance}");
            currentBalance += transactionAmount;
            Console.WriteLine($"[UpdateBalance] Deposit Amount  : Rs. {transactionAmount}");
            Console.WriteLine($"[UpdateBalance] Updated Balance : Rs. {currentBalance}");
        }

        // 3. out Parameter
        public static void CalculateLoanDetails(
            decimal loanAmount,
            decimal annualInterestRate,
            int durationYears,
            out decimal totalInterest,
            out decimal totalRepayment,
            out decimal monthlyInstallment)
        {
            totalInterest = (loanAmount * annualInterestRate * durationYears) / 100m;
            totalRepayment = loanAmount + totalInterest;
            monthlyInstallment = totalRepayment / (durationYears * 12);
        }

        // ==================== STATIC METHODS ====================

        public static void DisplayBankName()
        {
            Console.WriteLine($"Welcome to {bankName}");
        }

        public static void DisplayBankStatistics()
        {
            Console.WriteLine("\n==================================== BANK STATISTICS");
            Console.WriteLine($"Bank Name          : {bankName}");
            Console.WriteLine($"Total Accounts     : {totalAccounts}");
            Console.WriteLine($"Total Transactions : {totalTransactions}");
        }

        public static bool ValidateAccountNumber(long number)
        {
            return number >= 1000000000L && number <= 9999999999L;
        }

        public static void DisplayMenu()
        {
            Console.WriteLine("\n==================================== BANKING MANAGEMENT SYSTEM");
            Console.WriteLine("1. Create Bank Account");
            Console.WriteLine("2. Deposit Amount");
            Console.WriteLine("3. Withdraw Amount");
            Console.WriteLine("4. Check Balance");
            Console.WriteLine("5. Display Account Details");
            Console.WriteLine("6. Display Transaction History");
            Console.WriteLine("7. Calculate Interest");
            Console.WriteLine("8. Transfer Amount");
            Console.WriteLine("9. Display Bank Statistics");
            Console.WriteLine("10. Exit");
            Console.Write("Enter your choice: ");
        }
    }
}
