using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BankAccuntServices.models
{
    //public class CustomerDashboardModel
    //{
    //    // Personal Info
    //    public string CustomerId { get; set; }
    //    public string CustomerName { get; set; }
    //    public string PhoneNumber { get; set; }
    //    public DateTime? CustomerDOB { get; set; }
    //    public string CustomerAddress { get; set; }
    //    public string CustomerEmail { get; set; }
    //    public string PAN { get; set; }

    //    // Login Info
    //    public string UserName { get; set; }

    //    // Accounts
    //    public List<AccountInfo> Accounts { get; set; } = new List<AccountInfo>();
    //}

    public class CustomerDashboardModel
    {
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime? CustomerDOB { get; set; }
        public string CustomerAddress { get; set; }
        public string CustomerEmail { get; set; }
        public string PAN { get; set; }
        public string UserName { get; set; }
        

        // All account types
        public List<SavingsAccountModel1> SavingsAccounts { get; set; } = new List<SavingsAccountModel1>();
        public List<FixedDepositModel1> FixedDeposits { get; set; } = new List<FixedDepositModel1>();
        public List<LoanAccountModel1> LoanAccounts { get; set; } = new List<LoanAccountModel1>();

    }


    public class AccountInfo
    {
        public string AccountId { get; set; }
        public string AccountType { get; set; }   // SB, FD, LN
        public string AccountStatus { get; set; }
        public DateTime? OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public decimal? Amount { get; set; } // For FD/SB/Loan
        public decimal? ROI { get; set; }    // Only for FD
        public decimal? MaturityAmount { get; set; } // Only for FD
    }

    public class FDCustomerModel
    {
        public string FDAccountId { get; set; }
        public string CustomerId { get; set; }
        public decimal Amount { get; set; }
        public decimal ROI { get; set; }
        public decimal MaturityAmount { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime CloseDate { get; set; }
        public string AccountStatus { get; set; }
    }

    public class SavingsAccountModel1
    {
        public string SBAccountId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }

        // Account Info
        public DateTime? OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }
        public string AccountStatus { get; set; }

        // Savings Info
        public decimal Balance { get; set; }
        public string Remarks { get; set; }

        public List<SavingsTransactionModel> Transactions { get; set; }
        // Latest Transaction (optional, for dashboard)
        public DateTime? LastTransactionDate { get; set; }
        public string LastTransactionType { get; set; }
        public decimal? LastTransactionAmount { get; set; }
    }

    public class FixedDepositModel1
    {
        public string FDAccountId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }

        // FD Info
        public decimal Amount { get; set; }
        public decimal ROI { get; set; }
        public decimal MaturityAmount { get; set; }

        // Dates
        public DateTime? OpenDate { get; set; }
        public DateTime? CloseDate { get; set; }

        // Account Status
        public string AccountStatus { get; set; }

        // Latest FD Transaction
        public DateTime? LastTransactionDate { get; set; }
        public string LastTransactionType { get; set; }
        public decimal? LastTransactionAmount { get; set; }
    }

    public class LoanAccountModel1
    {
        public string LNAccountId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }

        // Loan Details
        public decimal LoanAmount { get; set; }
        public decimal Interest { get; set; }
        public decimal TotalPayable { get; set; }
        public decimal DueAmount { get; set; }
        public decimal TimePeriod { get; set; }
        public int MonthDueDate { get; set; }

        // Dates
        public DateTime? StartDate { get; set; }
        public DateTime? CloseDate { get; set; }

        // Account Info
        public string AccountStatus { get; set; }

        // Latest Loan Transaction
        public DateTime? LastTransactionDate { get; set; }
        public string LastTransactionType { get; set; }
        public decimal? LastTransactionAmount { get; set; }
        public decimal? Penalty { get; set; }
        public decimal? EMI { get; set; }
        public string Approval { get; set; }   // YES, NO, PEN
        public string Remarks { get; set; }    // Any remark text
    }


}
