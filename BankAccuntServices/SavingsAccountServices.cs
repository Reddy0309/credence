using BankAccountData;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccuntServices
{
    public class SavingsAccountService
    {
        private readonly BankAccFDBEntities db;

        public SavingsAccountService()
        {
            db = new BankAccFDBEntities();
        }

        public List<SavingsAccountServiceModel> GetAllSavingsAccounts()
        {
            return db.SavingsAccounts.Select(s => new SavingsAccountServiceModel
            {
                SBAccountId = s.SBAccountId,
                CustomerId = s.CustomerId,
                CustomerName = s.Customer.CustomerName,
                Balance = (decimal)s.Balance,
            
            }).ToList();
        }
        public int CreateNewSavingsAccount(string customerId, decimal openingAmount, int createdBy)
        {
            try
            {
                if (openingAmount < 1000)
                    throw new Exception("Minimum opening deposit must be Rs. 1000.");

               
                var customer = db.Customers.FirstOrDefault(c => c.CustomerId == customerId);
                if (customer == null)
                    throw new Exception("Invalid customer ID.");

               
                bool isEmployeeOrManager = db.Employees.Any(e => e.PAN == customer.PAN);
                if (isEmployeeOrManager)
                    throw new Exception("Bank employees/managers cannot be customers.");

               
                bool hasAccount = db.SavingsAccounts.Any(a => a.CustomerId == customerId);
                if (hasAccount)
                    throw new Exception("Customer already has a savings account.");

                int nextNum = db.Accounts.Count(a => a.AccountId.StartsWith("SB")) + 1;
                string accountId = "SB" + nextNum.ToString("D5");

               
                var account = new Account
                {
                    AccountId = accountId,
                    CustomerId = customerId,
                    CreatedBy = createdBy,
                    OpenDate = DateTime.Now,
                    AccountStatus = "Active"
                };
                db.Accounts.Add(account);
                db.SaveChanges(); 

                // Insert into SavingsAccount table
                var savingsAccount = new SavingsAccount
                {
                    SBAccountId = accountId,
                    CustomerId = customerId,
                    Balance = openingAmount
                };
                db.SavingsAccounts.Add(savingsAccount);

                // Insert initial transaction
                var txn = new SavingsTransaction
                {
                    SBAccountId = accountId,
                    Amount = openingAmount,
                    TransactionType = "D",
                    TransactionDate = DateTime.Now
                };
                db.SavingsTransactions.Add(txn);

                db.SaveChanges();
                return 1; 
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating savings account: " + ex.InnerException?.Message ?? ex.Message);
                return 0;
            }
        }

        // Check if a customer already has a savings account
        public bool CustomerHasSavingsAccount(string customerId)
        {
            return db.SavingsAccounts.Any(a => a.CustomerId == customerId);
        }

       
        public List<CustomerServiceModel> GetEligibleCustomers()
        {
            var eligible = db.Customers
                .Where(c => c.Approval == "YES"
                            && !db.SavingsAccounts.Any(a => a.CustomerId == c.CustomerId)
                            && !db.Employees.Any(e => e.PAN == c.PAN))
                .Select(c => new CustomerServiceModel
                {
                    CustomerId = c.CustomerId,
                    CustomerName = c.CustomerName,
                    PAN = c.PAN
                })
                .ToList();

            return eligible;
        }

        public bool CloseSavingsAccount(string accountId)
        {
            try
            {
                var acc = db.Accounts.FirstOrDefault(a => a.AccountId == accountId);
                if (acc == null || acc.AccountStatus == "Closed")
                    return false;

                acc.AccountStatus = "Closed";
                acc.Closedate = DateTime.Now;

                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<SavingsAccountServiceModel> GetActiveSavingsAccounts()
        {
            var accounts = (from sa in db.SavingsAccounts
                            join c in db.Customers on sa.CustomerId equals c.CustomerId
                            join a in db.Accounts on sa.SBAccountId equals a.AccountId
                            where a.AccountStatus == "Active"
                            select new SavingsAccountServiceModel
                            {
                                SBAccountId = sa.SBAccountId,
                                CustomerId = c.CustomerId,
                                CustomerName = c.CustomerName,
                                Balance = (decimal)sa.Balance,
                                OpenDate = a.OpenDate,
                                CloseDate = a.Closedate,
                                AccountStatus = a.AccountStatus
                            }).ToList();

            return accounts;
        }

        // Get customer's savings account
        public SavingsAccountModel GetAccountByCustomer(string customerId)
        {
            var account = db.SavingsAccounts
                .FirstOrDefault(sa => sa.CustomerId == customerId);

            if (account == null) return null;

            return new SavingsAccountModel
            {
                SBAccountId = account.SBAccountId,
                CustomerId = account.CustomerId,
                Balance = account.Balance ?? 0
            };
        }

        // Get transaction history
        public List<SavingsTransactionModel> GetTransactions(string sbAccountId)
        {
            // Fetch from DB first
            var transactions = db.SavingsTransactions
                                 .Where(t => t.SBAccountId == sbAccountId)
                                 .OrderByDescending(t => t.TransactionDate)
                                 .ToList(); // <-- materialize first

            // Now project in memory
            return transactions
                   .Select(t => new SavingsTransactionModel
                   {
                       SBTransactionId = t.SBTransactionId,
                       SBAccountId = t.SBAccountId,
                       Amount = t.Amount ?? 0,
                       TransactionType = t.TransactionType.ToString(),
                        TransactionDate = t.TransactionDate ?? DateTime.MinValue
                   })
                   .ToList();
        }


        //// Deposit / Withdraw
        //public (bool success, string message) MakeTransaction(string sbAccountId, decimal amount, string type)
        //{
        //    var account = db.SavingsAccounts.FirstOrDefault(sa => sa.SBAccountId == sbAccountId);
        //    if (account == null)
        //        return (false, "Savings account not found.");

        //    if (type == "W" && amount <= 0)
        //        return (false, "Transaction amount must be greater than zero.");

        //    if (type == "W" && account.Balance - amount < 1000) // Minimum balance check
        //        return (false, "Insufficient balance. Minimum balance of ₹1000 must be maintained.");

        //    if (type ==" W" && (account.Balance ?? 0) < amount)
        //        return (false, "Insufficient balance.");

        //    if (type == "D" && amount < 100)
        //        return (false, "Minimum Deposit Amount should be 100");

        //    // Update balance
        //    account.Balance = type == "D"
        //        ? (account.Balance ?? 0) + amount
        //        : (account.Balance ?? 0) - amount;

        //    // Add transaction
        //    var txn = new SavingsTransaction
        //    {
        //        SBAccountId = sbAccountId,
        //        Amount = amount,
        //        TransactionType = type,
        //        TransactionDate = DateTime.Now
        //    };
        //    db.SavingsTransactions.Add(txn);

        //    try
        //    {
        //        db.SaveChanges();
        //        return (true, $"{(type =="D" ? "Deposit" : "Withdrawal")} successful.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return (false, "Error: " + ex.Message);
        //    }
        //}

        // ===== Fixes to MakeTransaction (small bug fixes) =====
        public (bool success, string message) MakeTransaction(string sbAccountId, decimal amount, string type)
        {
            var account = db.SavingsAccounts.FirstOrDefault(sa => sa.SBAccountId == sbAccountId);
            if (account == null)
                return (false, "Savings account not found.");

            if (amount <= 0)
                return (false, "Transaction amount must be greater than zero.");

            // Normalize transaction type
            type = (type ?? "").Trim().ToUpper();

            if (type == "W" && (account.Balance ?? 0) - amount < 1000) // Minimum balance check
                return (false, "Insufficient balance. Minimum balance of ₹1000 must be maintained.");

            if (type == "W" && (account.Balance ?? 0) < amount)
                return (false, "Insufficient balance.");

            if (type == "D" && amount < 100)
                return (false, "Minimum Deposit Amount should be 100");

            // Update balance
            account.Balance = type == "D"
                ? (account.Balance ?? 0) + amount
                : (account.Balance ?? 0) - amount;

            // Add transaction
            var txn = new SavingsTransaction
            {
                SBAccountId = sbAccountId,
                Amount = amount,
                TransactionType = type,            // use trimmed single letter
                TransactionDate = DateTime.Now,
                Remarks = type == "W" ? "Withdrawal" : "Deposit"
            };
            db.SavingsTransactions.Add(txn);

            try
            {
                db.SaveChanges();
                return (true, $"{(type == "D" ? "Deposit" : "Withdrawal")} successful.");
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Aggregate validation messages and return error
                var allErrors = ex.EntityValidationErrors
                    .SelectMany(e => e.ValidationErrors)
                    .Select(ve => $"Property: {ve.PropertyName}, Error: {ve.ErrorMessage}");
                var msg = "Validation Error(s): " + string.Join("; ", allErrors);
                return (false, msg);
            }
            catch (Exception ex)
            {
                return (false, "Error: " + ex.Message);
            }
        }


        // Get all active savings accounts (for Manager UI)
        public List<SavingsAccountModel> GetActiveSavingsAccounts2()
        {
            return db.SavingsAccounts
                     .Where(sa => sa.Balance != null)
                     .Select(sa => new SavingsAccountModel
                     {
                         SBAccountId = sa.SBAccountId,
                         CustomerId = sa.CustomerId,
                         Balance = sa.Balance ?? 0
                     }).ToList();
        }

        public (bool success, string message) PerformNeftTransfer(string fromAccountId, string toAccountId, decimal amount)
        {
            try
            {
                // 1️⃣ Validate both accounts exist
                var from = db.SavingsAccounts.FirstOrDefault(a => a.SBAccountId == fromAccountId);
                var to = db.SavingsAccounts.FirstOrDefault(a => a.SBAccountId == toAccountId);

                if (from == null)
                    return (false, "From account not found.");
                if (to == null)
                    return (false, "To account not found.");

                // 2️⃣ Validate basic rules
                if (fromAccountId == toAccountId)
                    return (false, "Cannot transfer to the same account.");

                if (!toAccountId.StartsWith("SB"))
                    return (false, "Invalid target account ID. Must start with 'SB'.");

                if (amount <= 0)
                    return (false, "Transfer amount must be greater than zero.");

                if (from.Balance < amount)
                    return (false, "Insufficient balance.");

                if (from.Balance - amount < 1000)
                    return (false, "Minimum ₹1000 balance must be maintained.");

                // 3️⃣ Perform balance updates
                from.Balance -= amount;
                to.Balance += amount;

                // 4️⃣ Record both transactions
                AddTransaction(from.SBAccountId, amount, 'W', "NEFT-OUT");
                AddTransaction(to.SBAccountId, amount, 'D', "NEFT-IN");

                // 5️⃣ Save all changes
                db.SaveChanges();

                return (true, $"₹{amount:N2} transferred successfully from {fromAccountId} to {toAccountId}.");
            }
            catch (Exception ex)
            {
                return (false, "Error during transfer: " + ex.Message);
            }
        }

        // Record a transaction entry
        private void AddTransaction(string sbAccountId, decimal amount, char type, string remarks)
        {
            var txn = new SavingsTransaction
            {
                SBAccountId = sbAccountId,
                Amount = amount,
                TransactionType = type.ToString(),
                TransactionDate = DateTime.Now,
                Remarks = remarks
            };

            db.SavingsTransactions.Add(txn);
        }

        // Get account by ID
        private SavingsAccount GetAccountById(string sbAccountId)
        {
            return db.SavingsAccounts.FirstOrDefault(a => a.SBAccountId == sbAccountId);
        }

        // Save DB changes safely
        private void SaveChanges()
        {
            db.SaveChanges();
        }


    }
}
