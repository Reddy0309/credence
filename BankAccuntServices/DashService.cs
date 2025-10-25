using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices
{
    using BankAccountData;
    using BankAccuntServices.models;
    using System.Linq;

    public class DashService
    {
        private readonly BankAccFDBEntities db;

        public DashService()
        {
            db = new BankAccFDBEntities();
        }

        public DashboardServiceModel GetSummary()
        {
            var summary = new DashboardServiceModel
            {
                TotalEmployees = db.LoginDatas.Count(ld => ld.UserRole == "Employee" || ld.UserRole == "Manager"),
                TotalCustomers = db.Customers.Count(),

                // Fixed Deposits
                TotalFDAccounts = db.Accounts.Count(a => a.AccountId.StartsWith("FD")),
                TotalFDAmount = db.FixedDeposits.Sum(fd => (decimal?)fd.Amount) ?? 0,

                // Savings Accounts
                TotalSavingsAccounts = db.Accounts.Count(a => a.AccountId.StartsWith("SB")),
                TotalSavingsBalance = 0, // Not available

                // Loan Accounts
                TotalLoanAccounts = db.Accounts.Count(a => a.AccountId.StartsWith("LN")),
                TotalLoanAmount = 0 // Not available
            };

            return summary;
        }


    }

}
