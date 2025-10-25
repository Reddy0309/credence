using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class AccountModel
    {
        public string AccountId { get; set; }
        public string CustomerId { get; set; }
        public int CreatedBy { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public string AccountStatus { get; set; }
    }

    public class SavingsAccountModel
    {
        public string SBAccountId { get; set; }
        public string CustomerId { get; set; }
        public decimal Balance { get; set; }

        
        public AccountModel Account { get; set; }
    }

    public class SavingsTransactionModel
    {
        public int SBTransactionId { get; set; }
        public string SBAccountId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } // 'D' = Deposit, 'W' = Withdraw
        public DateTime? TransactionDate { get; set; }
        public string Remarks { get; set; }

       
        public SavingsAccountModel SavingsAccount { get; set; }
    }

    public class CustomerTransactionModel
    {
        public string CustomerId { get; set; }
        public string SBAccountId { get; set; }
        public decimal Balance { get; set; }

        // Transaction input
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } // 'D' or 'W'

      
        public List<SavingsTransactionModel> Transactions { get; set; }
    }
}
