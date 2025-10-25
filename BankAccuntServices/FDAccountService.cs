using BankAccountData;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;

namespace BankAccuntServices
{
    public class FDAccountService
    {
        private readonly BankAccFDBEntities db;

        public FDAccountService()
        {
            db = new BankAccFDBEntities();
        }

        // Create FD Account
        public FDAccountServiceModel CreateFDAccount(string customerId, decimal amount, int years, string createdBy)
        {
            if (amount < 10000)
                throw new Exception("Minimum Fixed Deposit amount is ₹10,000.");
            if (years <= 0)
                throw new Exception("FD duration must be at least 1 year.");

            var customer = db.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer == null)
                throw new Exception("Invalid customer ID.");

            // ROI calculation
            decimal roi = years <= 1 ? 6 : years <= 2 ? 7 : 8;

            int age = customer.CustomerDOB.HasValue
                ? (int)((DateTime.Now - customer.CustomerDOB.Value).TotalDays / 365.25)
                : 0;
            if (age >= 60) roi += 0.5m; // senior bonus

            decimal maturityAmount = amount * (decimal)Math.Pow((double)(1 + roi / 100), years);

            // Generate FD Account ID
            int nextNum = db.FixedDeposits.Count() + 1;
            string fdAccountId = "FD" + nextNum.ToString("D5");

            DateTime openDate = DateTime.Now;
            DateTime closeDate = openDate.AddYears(years);

            // Create EF entity
            var fdEntity = new FixedDeposit
            {
                FDAccountId = fdAccountId,
                Customerid = customerId,
                OpenDate = openDate,
                CloseDate = closeDate,
                Amount = amount,
                ROI = roi,
                MaturityAmount = maturityAmount,
                FDStatus = "Active"
            };

            db.FixedDeposits.Add(fdEntity);

            // Optional: Create initial FD transaction
            var txn = new FDTransaction
            {
                FDAccountId = fdAccountId,
                TransactionDate = openDate,
                TransactionType = "D",
                TransactionAmount = amount,
                PerformedBy = createdBy

            };
            db.FDTransactions.Add(txn);

            int createdByInt;
            if (!int.TryParse(createdBy, out createdByInt))
                createdByInt = 0; // fallback if conversion fails

            var accEntity = new Account
            {
                AccountId = fdAccountId,
                CustomerId = customerId,
                CreatedBy = createdByInt,
                OpenDate = openDate,
                Closedate = closeDate,
                AccountStatus = "Active"
            };
            db.Accounts.Add(accEntity);

            try
            {
                db.SaveChanges();
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.InnerException?.Message
                            ?? ex.InnerException?.Message
                            ?? ex.Message;

                Console.WriteLine("💥 Database error details: " + inner);
                throw new Exception("Database error: " + inner);
            }

            // Return service model
            return new FDAccountServiceModel
            {
                FDAccountId = fdAccountId,
                CustomerId = customerId,
                CustomerName = customer.CustomerName,
                Amount = amount,
                ROI = roi,
                MaturityAmount = maturityAmount,
                OpenDate = openDate,
                CloseDate = closeDate,
                AccountStatus = "Active"
            };
        }

        public List<FDAccountServiceModel> GetAllFDAccounts()
        {
            return (from f in db.FixedDeposits
                    join c in db.Customers on f.Customerid equals c.CustomerId
                    join a in db.Accounts on f.FDAccountId equals a.AccountId
                    select new FDAccountServiceModel
                    {
                        FDAccountId = f.FDAccountId,
                        CustomerId = c.CustomerId,
                        CustomerName = c.CustomerName,
                        Amount = (decimal)f.Amount,
                        ROI = (decimal)f.ROI,
                        MaturityAmount = (decimal)f.MaturityAmount,
                        OpenDate = (DateTime)f.OpenDate,       // cast if nullable
                        CloseDate = (DateTime)f.CloseDate,     // cast if nullable
                        AccountStatus = a.AccountStatus
                    }).ToList();
        }


        public FDAccountServiceModel CloseFDAccount(string fdAccountId, string closedBy)
        {
            var fd = db.FixedDeposits.FirstOrDefault(f => f.FDAccountId == fdAccountId);
            if (fd == null)
                throw new Exception("Invalid FD Account ID.");

            if (fd.CloseDate > DateTime.Now)
                throw new Exception("FD cannot be closed before maturity date. Use 'Foreclose' for early closure.");

            var acc = db.Accounts.FirstOrDefault(a => a.AccountId == fdAccountId);
            if (acc == null)
                throw new Exception("Linked account not found.");

            if (acc.AccountStatus == "Closed" || acc.AccountStatus == "Foreclosed")
                throw new Exception("This FD account is already closed or foreclosed.");

            decimal maturityAmount = fd.MaturityAmount ?? 0;
            if (maturityAmount <= 0)
                throw new Exception("Invalid maturity amount for this FD.");

            
            acc.AccountStatus = "Closed";
            acc.Closedate = DateTime.Now;

          
            fd.FDStatus = "Closed";

           
            if (string.IsNullOrEmpty(closedBy) || !db.LoginDatas.Any(l => l.ID == closedBy))
                throw new Exception("Invalid Manager ID.");

            var txn = new FDTransaction
            {
                FDAccountId = fdAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = "Closed",
                TransactionAmount = maturityAmount,
                PerformedBy = closedBy
            };
            db.FDTransactions.Add(txn);

            db.SaveChanges();

            // Return updated model
            var customer = db.Customers.FirstOrDefault(c => c.CustomerId == fd.Customerid);

            return new FDAccountServiceModel
            {
                FDAccountId = fd.FDAccountId,
                CustomerId = fd.Customerid,
                CustomerName = customer?.CustomerName,
                Amount = fd.Amount ?? 0,
                ROI = fd.ROI ?? 0,
                MaturityAmount = maturityAmount,
                OpenDate = fd.OpenDate ?? DateTime.MinValue,
                CloseDate = fd.CloseDate ?? DateTime.MinValue,
                AccountStatus = "Closed"
            };
        }

        public List<FDCustomerModel> GetCustomerFDs(string customerId)
        {
            return (from f in db.FixedDeposits
                    join a in db.Accounts on f.FDAccountId equals a.AccountId
                    where a.CustomerId == customerId
                    select new FDCustomerModel
                    {
                        FDAccountId = f.FDAccountId,
                        CustomerId = f.Customerid,
                        Amount = f.Amount ?? 0,
                        ROI = f.ROI ?? 0,
                        MaturityAmount = f.MaturityAmount ?? 0,
                        OpenDate = f.OpenDate ?? DateTime.MinValue,
                        CloseDate = f.CloseDate ?? DateTime.MinValue,
                        AccountStatus = a.AccountStatus
                    }).ToList();
        }

        // Foreclose FD
        public FDCustomerModel ForecloseFD(string fdAccountId)
        {
            var fd = db.FixedDeposits.FirstOrDefault(f => f.FDAccountId == fdAccountId);
            if (fd == null) throw new Exception("FD Account not found.");

            var acc = db.Accounts.FirstOrDefault(a => a.AccountId == fdAccountId);
            if (acc == null) throw new Exception("Linked account not found.");

            if (acc.AccountStatus == "Closed" || acc.AccountStatus == "Foreclosed")
                throw new Exception("FD is already closed or foreclosed.");

            // Early closure: calculate foreclose amount
            TimeSpan duration = DateTime.Now - (fd.OpenDate ?? DateTime.Now);
            decimal months = (decimal)duration.TotalDays / 30;
            decimal yearlyROI = fd.ROI ?? 0;
            decimal forecloseAmount = fd.Amount ?? 0 + ((fd.Amount ?? 0) * yearlyROI / 100 * (months / 12));

            // Update account and FD status
            acc.AccountStatus = "Foreclosed";
            acc.Closedate = DateTime.Now;
            fd.FDStatus = "Foreclosed"; // optional column if exists

            // Add transaction
            db.FDTransactions.Add(new FDTransaction
            {
                FDAccountId = fdAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = "Foreclose"
            });

            db.SaveChanges();

            return new FDCustomerModel
            {
                FDAccountId = fd.FDAccountId,
                CustomerId = fd.Customerid,
                Amount = fd.Amount ?? 0,
                ROI = fd.ROI ?? 0,
                MaturityAmount = forecloseAmount,
                OpenDate = fd.OpenDate ?? DateTime.MinValue,
                CloseDate = DateTime.Now,
                AccountStatus = "Foreclosed"
            };
        }
    }
}
