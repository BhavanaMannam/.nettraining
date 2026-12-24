using System;
using System.Collections.Generic;

namespace BankingManagement
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<BankAccount> accounts = new List<BankAccount>();
            long nextAccountNumber = 1234567890L;
            int choice = 0;

            Console.Clear();
            BankAccount.DisplayBankName();
            Console.WriteLine("Create at least two bank accounts to demonstrate separate instance copies and shared static data.\n");

            // Create two initial BankAccount objects as required
            for (int i = 1; i <= 2; i++)
            {
                Console.WriteLine($"--- Setup Account #{i} ---");
                BankAccount acc = new BankAccount();
                acc.CreateAccount(nextAccountNumber++);
                accounts.Add(acc);
                Console.WriteLine();
            }

            Console.WriteLine("Press any key to open the Banking Menu...");
            Console.ReadKey();

            // do-while loop to repeatedly show menu until Exit (10)
            do
            {
                Console.Clear();
                BankAccount.DisplayBankName();
                BankAccount.DisplayMenu();

                if (!int.TryParse(Console.ReadLine(), out choice))
                {
                    Console.WriteLine("Invalid input. Please enter a number between 1 and 10.");
                    Pause();
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        BankAccount newAccount = new BankAccount();
                        newAccount.CreateAccount(nextAccountNumber++);
                        accounts.Add(newAccount);
                        Pause();
                        break;

                    case 2:
                        BankAccount? depAcc = FindAccount(accounts);
                        if (depAcc != null)
                        {
                            Console.Write("Do you want to deposit multiple amounts at once? (y/n): ");
                            string? batchChoice = Console.ReadLine();
                            if (batchChoice != null && batchChoice.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.Write("Enter comma-separated deposit amounts (e.g., 2000,-100,3500): ");
                                string[] parts = (Console.ReadLine() ?? "").Split(',');
                                decimal[] batchAmounts = new decimal[parts.Length];
                                for (int i = 0; i < parts.Length; i++)
                                {
                                    decimal.TryParse(parts[i].Trim(), out batchAmounts[i]);
                                }
                                depAcc.DepositMultiple(batchAmounts);
                            }
                            else
                            {
                                Console.Write("Enter Deposit Amount: Rs. ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal depAmt))
                                {
                                    depAcc.Deposit(depAmt);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid amount entered.");
                                }
                            }
                        }
                        Pause();
                        break;

                    case 3:
                        BankAccount? witAcc = FindAccount(accounts);
                        if (witAcc != null && witAcc.VerifyPin())
                        {
                            Console.Write("Enter Withdrawal Amount: Rs. ");
                            if (decimal.TryParse(Console.ReadLine(), out decimal witAmt))
                            {
                                witAcc.Withdraw(witAmt);
                            }
                            else
                            {
                                Console.WriteLine("Invalid amount entered.");
                            }
                        }
                        Pause();
                        break;

                    case 4:
                        BankAccount? balAcc = FindAccount(accounts);
                        if (balAcc != null)
                        {
                            Console.WriteLine($"Current Balance for {balAcc.accountHolderName} ({balAcc.accountNumber}): Rs. {balAcc.CheckBalance()}");
                        }
                        Pause();
                        break;

                    case 5:
                        BankAccount? detAcc = FindAccount(accounts);
                        if (detAcc != null)
                        {
                            detAcc.DisplayAccountDetails();
                        }
                        Pause();
                        break;

                    case 6:
                        BankAccount? txAcc = FindAccount(accounts);
                        if (txAcc != null)
                        {
                            txAcc.DisplayTransactions();
                        }
                        Pause();
                        break;

                    case 7:
                        BankAccount? intAcc = FindAccount(accounts);
                        if (intAcc != null)
                        {
                            intAcc.CalculateInterest();

                            Console.Write("\nWould you also like to calculate an EMI Loan Estimate (out parameters demo)? (y/n): ");
                            string? loanOpt = Console.ReadLine();
                            if (loanOpt != null && loanOpt.Trim().Equals("y", StringComparison.OrdinalIgnoreCase))
                            {
                                Console.Write("Enter Loan Amount (Rs.): ");
                                decimal.TryParse(Console.ReadLine(), out decimal loanAmt);
                                Console.Write("Enter Annual Interest Rate (%): ");
                                decimal.TryParse(Console.ReadLine(), out decimal loanRate);
                                Console.Write("Enter Duration (Years): ");
                                int.TryParse(Console.ReadLine(), out int years);

                                if (loanAmt > 0 && loanRate >= 0 && years > 0)
                                {
                                    BankAccount.CalculateLoanDetails(
                                        loanAmt,
                                        loanRate,
                                        years,
                                        out decimal totalInt,
                                        out decimal totalRepay,
                                        out decimal emi);

                                    Console.WriteLine($"\nLoan Amount         : Rs. {loanAmt}");
                                    Console.WriteLine($"Interest Rate       : {loanRate}% | Duration: {years} Years");
                                    Console.WriteLine($"Total Interest      : Rs. {totalInt}");
                                    Console.WriteLine($"Total Repayment     : Rs. {totalRepay}");
                                    Console.WriteLine($"Monthly Installment : Rs. {emi:F2}");
                                }
                                else
                                {
                                    Console.WriteLine("Invalid loan details entered.");
                                }
                            }
                        }
                        Pause();
                        break;

                    case 8:
                        Console.WriteLine("--- Sender Account ---");
                        BankAccount? sender = FindAccount(accounts);
                        if (sender != null && sender.VerifyPin())
                        {
                            Console.WriteLine("--- Receiver Account ---");
                            BankAccount? receiver = FindAccount(accounts);
                            if (receiver != null)
                            {
                                Console.Write("Enter Transfer Amount: Rs. ");
                                if (decimal.TryParse(Console.ReadLine(), out decimal transferAmt))
                                {
                                    sender.TransferAmount(receiver, transferAmt);
                                }
                                else
                                {
                                    Console.WriteLine("Invalid transfer amount.");
                                }
                            }
                        }
                        Pause();
                        break;

                    case 9:
                        BankAccount.DisplayBankStatistics();
                        Console.WriteLine("\nAll Registered Accounts Summary:");
                        foreach (BankAccount acc in accounts)
                        {
                            Console.WriteLine($"- {acc.accountNumber} | {acc.accountHolderName} | {acc.accountType} | Rs. {acc.balance} | {acc.GetCustomerCategory()}");
                        }
                        Pause();
                        break;

                    case 10:
                        Console.WriteLine("Thank you for using ABC Bank Management System. Exiting...");
                        break;

                    default:
                        Console.WriteLine("Invalid menu option. Please select a valid option (1 - 10).");
                        Pause();
                        break;
                }

                if (choice == 10)
                {
                    break;
                }
            } while (choice != 10);
        }

        private static BankAccount? FindAccount(List<BankAccount> accounts)
        {
            Console.Write("Enter 10-digit Account Number: ");
            if (!long.TryParse(Console.ReadLine(), out long accNum) || !BankAccount.ValidateAccountNumber(accNum))
            {
                Console.WriteLine("Error: Invalid account number format. Must be a 10-digit number.");
                return null;
            }

            foreach (BankAccount acc in accounts)
            {
                if (acc.accountNumber == accNum)
                {
                    return acc;
                }
            }

            Console.WriteLine("Error: Account not found.");
            return null;
        }

        private static void Pause()
        {
            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }
}
