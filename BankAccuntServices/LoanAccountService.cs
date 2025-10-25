using BankAccountData;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccuntServices
{
    public class LoanAccountService
    {
        private readonly BankAccFDBEntities db = new BankAccFDBEntities();

        //public List<LoanAccountModel> GetApprovedCustomers()
        //{
        //    return db.Customers
        //             .Where(c => c.Approval == "Yes")
        //             .Select(c => new LoanAccountModel
        //             {
        //                 CustomerId = c.CustomerId,
        //                 CustomerName = c.CustomerName,
        //                 CustomerDOB = c.CustomerDOB ?? DateTime.MinValue
        //             })
        //             .ToList();
        //}

        public List<LoanAccountModel> GetApprovedCustomers()
        {
            return db.Customers
                     .Where(c => c.Approval == "Yes"
                                 && db.Accounts.Any(a => a.CustomerId == c.CustomerId && a.AccountId.StartsWith("SB")))
                     .Select(c => new LoanAccountModel
                     {
                         CustomerId = c.CustomerId,
                         CustomerName = c.CustomerName,
                         CustomerDOB = c.CustomerDOB ?? DateTime.MinValue
                     })
                     .ToList();
        }




        // Generate next Loan Account ID like LN0001
        private string GenerateLoanAccountId()
        {
            var lastId = db.LoanAccounts
                .OrderByDescending(a => a.LNAccountId)
                .Select(a => a.LNAccountId)
                .FirstOrDefault();

            int nextNumber = 1;
            if (!string.IsNullOrEmpty(lastId) && lastId.Length > 2)
            {
                nextNumber = int.Parse(lastId.Substring(2)) + 1;
            }

            return "LN" + nextNumber.ToString("D4");
        }

        public LoanAccountModel CalculateLoanDetails(string customerId, decimal loanAmount, decimal monthlyIncome, decimal timePeriod)
        {
            var customer = db.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            if (loanAmount < 10000)
                throw new Exception("Minimum loan amount is ₹10,000.");

            int age = customer.CustomerDOB.HasValue
                ? (int)((DateTime.Now - customer.CustomerDOB.Value).TotalDays / 365.25)
                : 0;

            bool isSenior = age >= 60;

            if (isSenior && loanAmount > 100000)
                throw new Exception("Senior citizens cannot be sanctioned a loan greater than ₹1,00,000.");

            decimal roi;
            if (isSenior) roi = 9.5M;
            else if (loanAmount <= 500000) roi = 10M;
            else if (loanAmount <= 1000000) roi = 9.5M;
            else roi = 9M;

            int months = (int)(timePeriod * 12);
            decimal monthlyRate = roi / (12 * 100);
            decimal emi = loanAmount * monthlyRate * (decimal)Math.Pow((double)(1 + monthlyRate), months)
                          / (decimal)(Math.Pow((double)(1 + monthlyRate), months) - 1);

            if (emi > (monthlyIncome * 0.6M))
                throw new Exception("EMI exceeds 60% of monthly income.");

            decimal totalPayable = emi * months;

            return new LoanAccountModel
            {
                CustomerId = customerId,
                CustomerName = customer.CustomerName,
                CustomerDOB = customer.CustomerDOB ?? DateTime.MinValue,
                LoanAmount = loanAmount,
                TimePeriod = timePeriod,
                Interest = roi,
                EMI = emi,
                TotalPayable = Math.Round(totalPayable, 2),
                DueAmount = Math.Round(totalPayable, 2)
            };
        }
        // Open new loan account
        public LoanAccountModel CreateLoanAccount(string customerId, decimal loanAmount, decimal monthlyIncome, decimal timePeriod, int managerId)
        {
            var details = CalculateLoanDetails(customerId, loanAmount, monthlyIncome, timePeriod);

            string lnId = GenerateLoanAccountId();

            // Create Account entry
            var acc = new Account
            {
                AccountId = lnId,
                CustomerId = customerId,
                CreatedBy = managerId,
                OpenDate = DateTime.Now,
                AccountStatus = "Pending"

            };
            db.Accounts.Add(acc);

            // Create LoanAccount entry
            var loan = new LoanAccount
            {
                LNAccountId = lnId,
                CustomerId = customerId,
                LoanAmount = loanAmount,
                StartDate = DateTime.Now,
                TimePeriod = timePeriod,
                MonthDuedate = DateTime.Now.Day,
                Interest = details.Interest,
                TotalPayable = details.TotalPayable,
                DueAmount = details.DueAmount,
                EMI = details.EMI,
            };
            db.LoanAccounts.Add(loan);

            // Create first transaction
            var txn = new LoanTransaction
            {
                LNAccountId = lnId,
                TransactionDate = DateTime.Now,
                TransactionType = "Waiting",
                Amount = loanAmount,
                Penality = 0,
                EMI = details.EMI
            };
            db.LoanTransactions.Add(txn);

            db.SaveChanges();

            details.LNAccountId = lnId;
            return details;
        }

        public List<LoanAccountModel> GetPendingLoanRequests()
        {
            var pendingLoans = (from ln in db.LoanAccounts
                                join acc in db.Accounts on ln.LNAccountId equals acc.AccountId
                                join txn in db.LoanTransactions on ln.LNAccountId equals txn.LNAccountId
                                join cust in db.Customers on ln.CustomerId equals cust.CustomerId
                                where txn.TransactionType == "Waiting"
                                select new LoanAccountModel
                                {
                                    LNAccountId = ln.LNAccountId,
                                    CustomerId = ln.CustomerId,
                                    CustomerName = cust.CustomerName,
                                    LoanAmount = (decimal)ln.LoanAmount,
                                    Interest = (decimal)ln.Interest,
                                    TotalPayable = (decimal)ln.TotalPayable,
                                    DueAmount = (decimal)ln.DueAmount,
                                    StartDate = ln.StartDate ?? DateTime.MinValue,
                                    //AccountStatus = acc.AccountStatus,
                                    EMI = (decimal)(ln.LoanAmount * (ln.Interest / (12 * 100))), // or stored EMI
                                    TimePeriod = (decimal)ln.TimePeriod
                                }).ToList();

            return pendingLoans;
        }

        public List<LoanAccountModel> GetEMILoanRequests()
        {
            var pendingLoans = (from ln in db.LoanAccounts
                                join acc in db.Accounts on ln.LNAccountId equals acc.AccountId
                                join txn in db.LoanTransactions on ln.LNAccountId equals txn.LNAccountId
                                join cust in db.Customers on ln.CustomerId equals cust.CustomerId
                                where txn.TransactionType == "Waiting"
                                select new LoanAccountModel
                                {
                                    LNAccountId = ln.LNAccountId,
                                    CustomerId = ln.CustomerId,
                                    CustomerName = cust.CustomerName,
                                    LoanAmount = (decimal)ln.LoanAmount,
                                    Interest = (decimal)ln.Interest,
                                    TotalPayable = (decimal)ln.TotalPayable,
                                    DueAmount = (decimal)ln.DueAmount,
                                    StartDate = ln.StartDate ?? DateTime.MinValue,
                                    //AccountStatus = acc.AccountStatus,
                                    EMI = (decimal)(ln.LoanAmount * (ln.Interest / (12 * 100))), // or stored EMI
                                    TimePeriod = (decimal)ln.TimePeriod
                                }).ToList();

            return pendingLoans;
        }

        public void UpdateLoanStatus(string lnAccountId, string accountStatus, string transactionType, string rejectionReason = null)
        {
            var account = db.Accounts.FirstOrDefault(a => a.AccountId == lnAccountId);
            if (account == null)
                throw new Exception($"Account '{lnAccountId}' not found.");

            account.AccountStatus = accountStatus;
            if (transactionType.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                account.Closedate = DateTime.Now;

            // Get the latest transaction for this loan account
            var txn = db.LoanTransactions
                        .Where(t => t.LNAccountId == lnAccountId)
                        .OrderByDescending(t => t.TransactionDate)
                        .FirstOrDefault();

            if (txn == null)
                throw new Exception("No transaction found for this loan account.");

            txn.TransactionType = transactionType;

            // Set remarks properly
            if (transactionType.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                txn.Remarks = string.IsNullOrWhiteSpace(rejectionReason) ? "Loan rejected" : rejectionReason;
            else if (transactionType.Equals("Sanctioned", StringComparison.OrdinalIgnoreCase))
                txn.Remarks = "Loan sanctioned successfully";
            System.Diagnostics.Debug.WriteLine($"Updating txn.Remarks to: {txn.Remarks}");

            db.SaveChanges(); // Save changes after updating both account and transaction
        }


        //public LoanAccountModel PayEMI(string lnAccountId, decimal amount)
        //{
        //    if (string.IsNullOrEmpty(lnAccountId))
        //        throw new ArgumentException("Loan account ID is required.");

        //    if (amount <= 0)
        //        throw new ArgumentException("Amount must be greater than 0.");

        //    // Fetch loan account
        //    var loan = db.LoanAccounts.FirstOrDefault(l => l.LNAccountId == lnAccountId);
        //    if (loan == null)
        //        throw new Exception("Loan account not found.");

        //    // Fetch customer's savings account
        //    var sbAccount = db.Accounts
        //        .Join(db.SavingsAccounts, a => a.AccountId, s => s.SBAccountId, (a, s) => new { a, s })
        //        .Where(x => x.a.CustomerId == loan.CustomerId)
        //        .Select(x => x.s)
        //        .FirstOrDefault();

        //    if (sbAccount == null)
        //        throw new Exception("Customer does not have a Savings Bank account.");

        //    if (amount > sbAccount.Balance)
        //        throw new Exception("Insufficient balance in Savings Bank account.");

        //    if (amount > loan.DueAmount)
        //        throw new Exception("Amount exceeds remaining due.");

        //    // Deduct EMI from Savings account
        //    sbAccount.Balance -= amount;

        //    // Create Savings Transaction for EMI payment
        //    var sbTxn = new SavingsTransaction
        //    {
        //        SBAccountId = sbAccount.SBAccountId,
        //        TransactionDate = DateTime.Now,
        //        TransactionType = "W", // Withdrawal
        //        Amount = amount,
        //        Remarks = $"EMI payment for Loan {lnAccountId}"
        //    };
        //    db.SavingsTransactions.Add(sbTxn);

        //    // Create Loan Transaction for EMI payment
        //    var loanTxn = new LoanTransaction
        //    {
        //        LNAccountId = lnAccountId,
        //        TransactionDate = DateTime.Now,
        //        TransactionType = "EMI Payment",
        //        Amount = amount,
        //        Penality = 0,
        //        EMI = loan.EMI,
        //        Remarks = "EMI Payment"
        //    };
        //    db.LoanTransactions.Add(loanTxn);

        //    // Update Loan Due Amount
        //    loan.DueAmount -= amount;
        //    if (loan.DueAmount <= 0)
        //    {
        //        loan.DueAmount = 0;

        //        // Close the Loan Account if fully paid
        //        var acc = db.Accounts.FirstOrDefault(a => a.AccountId == lnAccountId);
        //        if (acc != null)
        //            acc.AccountStatus = "Closed";
        //    }

        //    try
        //    {
        //        db.SaveChanges();
        //    }
        //    catch (System.Data.Entity.Validation.DbEntityValidationException ex)
        //    {
        //        foreach (var validationErrors in ex.EntityValidationErrors)
        //        {
        //            foreach (var validationError in validationErrors.ValidationErrors)
        //            {
        //                System.Diagnostics.Debug.WriteLine($"Property: {validationError.PropertyName}, Error: {validationError.ErrorMessage}");
        //            }
        //        }
        //        throw; // rethrow after logging
        //    }


        //    // Return updated loan info along with updated Savings balance
        //    return new LoanAccountModel
        //    {
        //        LNAccountId = loan.LNAccountId,
        //        CustomerId = loan.CustomerId,
        //        LoanAmount = loan.LoanAmount ?? 0,
        //        EMI = loan.EMI ?? 0,
        //        DueAmount = loan.DueAmount ?? 0,
        //        TotalPayable = loan.TotalPayable ?? 0,
        //        Interest = loan.Interest ?? 0,
        //        TimePeriod = loan.TimePeriod ?? 0,
        //        StartDate = loan.StartDate ?? DateTime.MinValue,
        //        SBAccountBalance = sbAccount.Balance
        //    };
        //}

        // ===== Replacement PayEMI with better validation logging and consistent types =====
        public LoanAccountModel PayEMI(string lnAccountId, decimal amount)
        {
            if (string.IsNullOrEmpty(lnAccountId))
                throw new ArgumentException("Loan account ID is required.");
            if (amount <= 0)
                throw new ArgumentException("Amount must be greater than 0.");

            var loan = db.LoanAccounts.FirstOrDefault(l => l.LNAccountId == lnAccountId);
            if (loan == null)
                throw new Exception("Loan account not found.");

            var sbAccount = db.Accounts
                .Join(db.SavingsAccounts, a => a.AccountId, s => s.SBAccountId, (a, s) => new { a, s })
                .Where(x => x.a.CustomerId == loan.CustomerId)
                .Select(x => x.s)
                .FirstOrDefault();

            if (sbAccount == null)
                throw new Exception("Customer does not have a Savings Bank account.");

            if (amount > (sbAccount.Balance ?? 0))
                throw new Exception("Insufficient balance in Savings Bank account.");

            if (amount > (loan.DueAmount ?? 0))
                throw new Exception("Amount exceeds remaining due.");

            // Deduct EMI from Savings account
            sbAccount.Balance = (sbAccount.Balance ?? 0) - amount;

            // Create Savings Transaction for EMI payment
            var sbTxn = new SavingsTransaction
            {
                SBAccountId = sbAccount.SBAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = "W", // Withdrawal
                Amount = amount,
                Remarks = $"EMI payment for Loan {lnAccountId}"
            };
            db.SavingsTransactions.Add(sbTxn);

            // Create Loan Transaction for EMI payment
            var loanTxn = new LoanTransaction
            {
                LNAccountId = lnAccountId,
                TransactionDate = DateTime.Now,
                TransactionType = "EMI", // use short code to avoid length constraints
                Amount = amount,
                Penality = 0M,
                EMI = loan.EMI ?? 0M,
                Remarks = "EMI Payment"
            };
            db.LoanTransactions.Add(loanTxn);

            // Update Loan Due Amount
            loan.DueAmount = (loan.DueAmount ?? 0M) - amount;
            if (loan.DueAmount <= 0)
            {
                loan.DueAmount = 0;
                var acc = db.Accounts.FirstOrDefault(a => a.AccountId == lnAccountId);
                if (acc != null)
                    acc.AccountStatus = "Closed";
            }

            try
            {
                db.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                // Log detailed validation info and rethrow with info so you can see it in Output
                var sb = new System.Text.StringBuilder();
                foreach (var validationErrors in ex.EntityValidationErrors)
                {
                    foreach (var validationError in validationErrors.ValidationErrors)
                    {
                        var line = $"Property: {validationError.PropertyName}, Error: {validationError.ErrorMessage}";
                        System.Diagnostics.Debug.WriteLine(line);
                        sb.AppendLine(line);
                    }
                }
                throw new Exception("Validation failed on SaveChanges():\n" + sb.ToString(), ex);
            }

            return new LoanAccountModel
            {
                LNAccountId = loan.LNAccountId,
                CustomerId = loan.CustomerId,
                LoanAmount = loan.LoanAmount ?? 0,
                EMI = loan.EMI ?? 0,
                DueAmount = loan.DueAmount ?? 0,
                TotalPayable = loan.TotalPayable ?? 0,
                Interest = loan.Interest ?? 0,
                TimePeriod = loan.TimePeriod ?? 0,
                StartDate = loan.StartDate ?? DateTime.MinValue,
                SBAccountBalance = sbAccount.Balance
            };
        }


        public LoanAccountModel GetLoanById(string lnAccountId, bool includeClosed = false)
        {
            var loanQuery = db.LoanAccounts.AsQueryable();

            if (!includeClosed)
                loanQuery = loanQuery.Where(l => l.DueAmount > 0); // only active loans

            var loan = loanQuery.FirstOrDefault(l => l.LNAccountId == lnAccountId);
            if (loan == null) return null;

            var sbAccount = db.Accounts
                .Join(db.SavingsAccounts, a => a.AccountId, s => s.SBAccountId, (a, s) => new { a, s })
                .Where(x => x.a.CustomerId == loan.CustomerId)
                .Select(x => x.s)
                .FirstOrDefault();

            return new LoanAccountModel
            {
                LNAccountId = loan.LNAccountId,
                CustomerId = loan.CustomerId,
                LoanAmount = (decimal)loan.LoanAmount,
                EMI = (decimal)loan.EMI,
                DueAmount = (decimal)loan.DueAmount,
                TotalPayable = (decimal)loan.TotalPayable,
                Interest = (decimal)loan.Interest,
                TimePeriod = (decimal)loan.TimePeriod,
                StartDate = loan.StartDate ?? DateTime.Today,
                SBAccountBalance = sbAccount?.Balance ?? 0
            };
        }

        public List<LoanAccountModel> GetCustomerLoans(string customerId)
        {
            var sanctionedLoans = (
                from ln in db.LoanAccounts
                join txn in db.LoanTransactions on ln.LNAccountId equals txn.LNAccountId
                where ln.CustomerId == customerId
                && (ln.DueAmount ?? 0) > 0
                && txn.TransactionDate == (
                    db.LoanTransactions
                        .Where(t2 => t2.LNAccountId == ln.LNAccountId)
                        .Max(t2 => (DateTime?)t2.TransactionDate)
                   ) // Get only latest transaction
                && txn.TransactionType == "Sanctioned"
                select new LoanAccountModel
                {
                    LNAccountId = ln.LNAccountId,
                    LoanAmount = ln.LoanAmount ?? 0,
                    EMI = ln.EMI ?? 0,
                    DueAmount = ln.DueAmount ?? 0,
                    TotalPayable = ln.TotalPayable ?? 0,
                    Interest = ln.Interest ?? 0,
                    TimePeriod = ln.TimePeriod ?? 0,
                    StartDate = ln.StartDate ?? DateTime.MinValue
                }
            ).ToList();

            return sanctionedLoans;
        }



        public List<LoanAccountModel> GetClosableLoans()
        {
            return db.LoanAccounts
                     .Where(l => l.DueAmount == 0)
                     .Select(l => new LoanAccountModel
                     {
                         LNAccountId = l.LNAccountId,
                         CustomerId = l.CustomerId,
                         LoanAmount = (decimal)(l.LoanAmount ?? 0),
                         TotalPayable = (decimal)(l.TotalPayable ?? 0),
                         DueAmount = (decimal)(l.DueAmount ?? 0),
                         EMI = (decimal)(l.EMI ?? 0),
                         Interest = (decimal)(l.Interest ?? 0),
                         TimePeriod = (decimal)(l.TimePeriod ?? 0),
                         StartDate = (DateTime)l.StartDate
                     })
                     .ToList();
        }

        public bool CloseLoan(string lnAccountId, string closedBy)
        {
            var loan = db.LoanAccounts.FirstOrDefault(l => l.LNAccountId == lnAccountId);
            if (loan == null)
                throw new Exception("Loan account not found.");
            if (loan.DueAmount != 0)
                throw new Exception("Loan cannot be closed. Due amount is not zero.");

            var account = db.Accounts.FirstOrDefault(a => a.AccountId == lnAccountId);
            if (account == null)
                throw new Exception("Linked account not found.");

            account.AccountStatus = "Closed";

            db.LoanTransactions.Add(new LoanTransaction
            {
                LNAccountId = lnAccountId,
                Amount = 0,
                TransactionType = "CLOSE",
                TransactionDate = DateTime.Now,
                Remarks = $"Loan account closed by Manager {closedBy}",
                Penality = 0,
                EMI = 0
            });

            db.SaveChanges();
            return true;
        }


        // --- Employees ---
        public List<EmployeeServiceModel> GetAllEmployees()
        {
            return db.Employees.Select(e => new EmployeeServiceModel
            {
                EmployeeId = e.EmployeeId,
                EmployeeName = e.EmployeeName,
                DepartmentId = e.DepartmentId,
                Approval = e.Approval
            }).ToList();
        }

        // --- Customers ---
        public List<CustomerServiceModel> GetAllCustomers()
        {
            return db.Customers.Select(c => new CustomerServiceModel
            {
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                PhoneNumber = c.PhoneNumber,
                CustomerDOB = c.CustomerDOB,
                CustomerAddress = c.CustomerAddress,
                CustomerEmail = c.CustomerEmail,
                PAN = c.PAN,
                Approval = c.Approval
            }).ToList();
        }

        // --- Savings Accounts ---
        public List<SavingsAccountServiceModel> GetAllSavingsAccounts()
        {
            return db.SavingsAccounts.Select(s => new SavingsAccountServiceModel
            {
                SBAccountId = s.SBAccountId,
                CustomerId = s.CustomerId,
                Balance = (decimal)s.Balance,
               
            }).ToList();
        }

        // --- FD Accounts ---
        public List<FDAccountServiceModel> GetAllFDAccounts()
        {
            return db.FixedDeposits.Select(fd => new FDAccountServiceModel
            {
                FDAccountId = fd.FDAccountId,
                CustomerName = fd.Customer.CustomerName,
                Amount = (decimal)fd.Amount,
                TimePeriod = fd.CloseDate != null && fd.OpenDate != null
                     ? (decimal?)((fd.CloseDate.Value - fd.OpenDate.Value).TotalDays / 365)
                     : null,
                ROI = (decimal)fd.ROI,
                AccountStatus = fd.FDStatus,
                OpenDate = (DateTime)fd.OpenDate,
                CloseDate = (DateTime)fd.CloseDate
            }).ToList();
        }

        // --- Loan Accounts ---
        public List<LoanAccountModel> GetAllLoanAccounts()
        {
            using (var context = new BankAccFDBEntities())
            {
                var loans = (from loan in context.LoanAccounts
                             join cust in context.Customers
                             on loan.CustomerId equals cust.CustomerId
                             select new LoanAccountModel
                             {
                                 LNAccountId = loan.LNAccountId,
                                 CustomerId = loan.CustomerId,
                                 CustomerName = cust.CustomerName,
                                 LoanAmount = loan.LoanAmount ?? 0,
                                 StartDate = loan.StartDate ?? DateTime.MinValue,
                                 TimePeriod = loan.TimePeriod ?? 0,
                                 Interest = loan.Interest ?? 0,
                                 TotalPayable = loan.TotalPayable ?? 0,
                                 DueAmount = loan.DueAmount ?? 0,
                                 EMI = loan.EMI ?? 0,
                                 Transactions = context.LoanTransactions
                                     .Where(t => t.LNAccountId == loan.LNAccountId)
                                     .Select(t => new LoanTransaction1
                                     {
                                         LNTransactionId = t.LNTransactionId,
                                         LNAccountId = t.LNAccountId,
                                         Amount = t.Amount,
                                         TransactionType = t.TransactionType,
                                         TransactionDate = t.TransactionDate,
                                         Penality = t.Penality,
                                         Remarks = t.Remarks,
                                         EMI = t.EMI ?? 0
                                     }).ToList()
                             }).ToList();

                return loans;
            }
        }




    }
}
