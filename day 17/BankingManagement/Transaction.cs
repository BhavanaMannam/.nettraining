using System;

namespace BankingManagement
{
    public class Transaction
    {
        public string TransactionId { get; set; }
        public string TransactionType { get; set; }
        public decimal TransactionAmount { get; set; }
        public DateTime TransactionDateTime { get; set; }
        public decimal RemainingBalance { get; set; }

        public Transaction(
            string transactionId,
            string transactionType,
            decimal transactionAmount,
            DateTime transactionDateTime,
            decimal remainingBalance)
        {
            TransactionId = transactionId;
            TransactionType = transactionType;
            TransactionAmount = transactionAmount;
            TransactionDateTime = transactionDateTime;
            RemainingBalance = remainingBalance;
        }
    }
}
