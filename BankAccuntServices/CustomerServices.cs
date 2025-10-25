using BankAccountData;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices
{
    public class CustomerServices
    {
        private readonly BankAccFDBEntities _context;

        public CustomerServices()
        {
            _context = new BankAccFDBEntities();
        }

        public (bool success, string message) AddCustomer(CustomerServiceModel customer)
        {
            try
            {
                customer.PAN = customer.PAN?.ToUpper();

                // Check duplicates
                bool panExists = _context.Customers.Any(c => c.PAN == customer.PAN);
                if (panExists)
                    return (false, "PAN already exists.");

                bool phoneExists = _context.Customers.Any(c => c.PhoneNumber == customer.PhoneNumber);
                if (phoneExists)
                    return (false, "Phone number already exists.");

                bool idExists = _context.Customers.Any(c => c.CustomerId == customer.CustomerId);
                if (idExists)
                    return (false, "Customer ID already exists.");

                var newCustomer = new Customer
                {
                    CustomerId = customer.CustomerId,
                    CustomerName = customer.CustomerName,
                    PhoneNumber = customer.PhoneNumber,
                    CustomerDOB = customer.CustomerDOB,
                    CustomerAddress = customer.CustomerAddress,
                    CustomerEmail = customer.CustomerEmail,
                    PAN = customer.PAN,
                    Approval = customer.Approval ?? "PEN"
                };

                _context.Customers.Add(newCustomer);
                _context.SaveChanges();

                return (true, "Customer added successfully!");
            }
            catch (Exception ex)
            {
                return (false, "Error adding customer: " + ex.Message);
            }
        }

        public List<CustomerServiceModel> GetAllCustomers()
        {
            try
            {
                return _context.Customers
                    .Select(c => new CustomerServiceModel
                    {
                        CustomerId = c.CustomerId,
                        CustomerName = c.CustomerName,
                        PhoneNumber = c.PhoneNumber,
                        CustomerDOB = c.CustomerDOB,
                        CustomerAddress = c.CustomerAddress,
                        CustomerEmail = c.CustomerEmail,
                        PAN = c.PAN,
                        Approval = c.Approval
                    })
                    .ToList();
            }
            catch
            {
                return new List<CustomerServiceModel>();
            }
        }

        public bool UpdateApproval(string customerId, string approval)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer == null)
                return false;

            // Optional: validate approval value
            var validApprovals = new[] { "YES", "NO", "PEN" };
            if (!validApprovals.Contains(approval.ToUpper()))
                throw new ArgumentException("Invalid approval value.");

            customer.Approval = approval.ToUpper();
            _context.SaveChanges();
            return true;
        }

        public CustomerDashboardModel GetCustomerDashboard(string customerId)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer == null)
                throw new Exception("Customer not found.");

            var model = new CustomerDashboardModel
            {
                CustomerId = customer.CustomerId,
                CustomerName = customer.CustomerName,
                PhoneNumber = customer.PhoneNumber,
                CustomerDOB = customer.CustomerDOB,
                CustomerAddress = customer.CustomerAddress,
                CustomerEmail = customer.CustomerEmail,
                PAN = customer.PAN,
                UserName = _context.LoginDatas.FirstOrDefault(l => l.ID == customer.CustomerId)?.UserName
            };

            // ================================
            // 🔹 SAVINGS ACCOUNT DETAILS
            // ================================
            //var savingsAccounts = (from s in _context.SavingsAccounts
            //                       join a in _context.Accounts on s.SBAccountId equals a.AccountId
            //                       join c in _context.Customers on s.CustomerId equals c.CustomerId
            //                       where s.CustomerId == customerId
            //                       select new SavingsAccountModel1
            //                       {
            //                           SBAccountId = s.SBAccountId,
            //                           CustomerId = s.CustomerId,
            //                           CustomerName = c.CustomerName,
            //                           Balance =(decimal) s.Balance,
            //                           OpenDate = a.OpenDate,
            //                           CloseDate = a.Closedate,
            //                           AccountStatus = a.AccountStatus,
            //                           LastTransactionDate = _context.SavingsTransactions
            //                               .Where(t => t.SBAccountId == s.SBAccountId)
            //                               .OrderByDescending(t => t.TransactionDate)
            //                               .Select(t => t.TransactionDate)
            //                               .FirstOrDefault(),
            //                           LastTransactionType = _context.SavingsTransactions
            //                               .Where(t => t.SBAccountId == s.SBAccountId)
            //                               .OrderByDescending(t => t.TransactionDate)
            //                               .Select(t => t.TransactionType)
            //                               .FirstOrDefault().ToString(),
            //                           LastTransactionAmount = _context.SavingsTransactions
            //                               .Where(t => t.SBAccountId == s.SBAccountId)
            //                               .OrderByDescending(t => t.TransactionDate)
            //                               .Select(t => t.Amount)
            //                               .FirstOrDefault(),
            //                           Remarks = _context.SavingsTransactions
            //                   .Where(t => t.SBAccountId == _context.SBAccountId)
            //                   .OrderByDescending(t => t.TransactionDate)
            //                   .Select(t => t.Remarks)
            //                   .FirstOrDefault()
            //                       }).ToList();

            var savingsAccounts = (from sa in _context.SavingsAccounts
                                   join a in _context.Accounts on sa.SBAccountId equals a.AccountId
                                   where sa.CustomerId == customerId
                                   select new SavingsAccountModel1
                                   {
                                       SBAccountId = sa.SBAccountId,
                                       AccountStatus = a.AccountStatus,
                                       OpenDate = a.OpenDate,
                                       CloseDate = a.Closedate,
                                       Balance = sa.Balance ?? 0,
                                       // 🟩 Include last transaction details
                                       LastTransactionDate = _context.SavingsTransactions
                                           .Where(t => t.SBAccountId == sa.SBAccountId)
                                           .OrderByDescending(t => t.TransactionDate)
                                           .Select(t => t.TransactionDate)
                                           .FirstOrDefault(),
                                       LastTransactionAmount = _context.SavingsTransactions
                                           .Where(t => t.SBAccountId == sa.SBAccountId)
                                           .OrderByDescending(t => t.TransactionDate)
                                           .Select(t => t.Amount)
                                           .FirstOrDefault(),
                                       LastTransactionType = _context.SavingsTransactions
                                           .Where(t => t.SBAccountId == sa.SBAccountId)
                                           .OrderByDescending(t => t.TransactionDate)
                                           .Select(t => t.TransactionType)
                                           .FirstOrDefault().ToString(),
                                       Remarks = _context.SavingsTransactions
                                           .Where(t => t.SBAccountId == sa.SBAccountId)
                                           .OrderByDescending(t => t.TransactionDate)
                                           .Select(t => t.Remarks)
                                           .FirstOrDefault()
                                   }).ToList();

            // ================================
            // 🔹 FIXED DEPOSIT DETAILS
            // ================================
            var fdAccounts = (from fd in _context.FixedDeposits
                              join a in _context.Accounts on fd.FDAccountId equals a.AccountId
                              join c in _context.Customers on fd.Customerid equals c.CustomerId
                              where fd.Customerid == customerId
                              select new FixedDepositModel1
                              {
                                  FDAccountId = fd.FDAccountId,
                                  CustomerId = fd.Customerid,
                                  CustomerName = c.CustomerName,
                                  Amount = (decimal)fd.Amount,
                                  ROI = (decimal)fd.ROI,
                                  MaturityAmount = (decimal)fd.MaturityAmount,
                                  OpenDate = fd.OpenDate,
                                  CloseDate = fd.CloseDate,
                                  AccountStatus = a.AccountStatus,
                                  LastTransactionDate = _context.FDTransactions
                                      .Where(t => t.FDAccountId == fd.FDAccountId)
                                      .OrderByDescending(t => t.TransactionDate)
                                      .Select(t => t.TransactionDate)
                                      .FirstOrDefault(),
                                  LastTransactionType = _context.FDTransactions
                                      .Where(t => t.FDAccountId == fd.FDAccountId)
                                      .OrderByDescending(t => t.TransactionDate)
                                      .Select(t => t.TransactionType)
                                      .FirstOrDefault(),
                                  LastTransactionAmount = _context.FDTransactions
                                      .Where(t => t.FDAccountId == fd.FDAccountId)
                                      .OrderByDescending(t => t.TransactionDate)
                                      .Select(t => t.TransactionAmount)
                                      .FirstOrDefault()
                              }).ToList();

            // ================================
            // 🔹 LOAN ACCOUNT DETAILS
            // ================================
            // ================================
            // 🔹 LOAN ACCOUNT DETAILS
            // ================================
            var loanAccounts = (from ln in _context.LoanAccounts
                                join a in _context.Accounts on ln.LNAccountId equals a.AccountId
                                join c in _context.Customers on ln.CustomerId equals c.CustomerId
                                where ln.CustomerId == customerId
                                select new LoanAccountModel1
                                {
                                    LNAccountId = ln.LNAccountId,
                                    CustomerId = ln.CustomerId,
                                    CustomerName = c.CustomerName,
                                    LoanAmount = (decimal)ln.LoanAmount,
                                    Interest = (decimal)ln.Interest,
                                    TotalPayable = (decimal)ln.TotalPayable,
                                    DueAmount = (decimal)ln.DueAmount,
                                    TimePeriod = (decimal)ln.TimePeriod,
                                    MonthDueDate = (int)ln.MonthDuedate,
                                    StartDate = ln.StartDate,
                                    CloseDate = a.Closedate,
                                    AccountStatus = a.AccountStatus,

                                    // Get the latest loan transaction
                                    LastTransactionDate = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.TransactionDate)
                                        .FirstOrDefault(),
                                    LastTransactionType = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.TransactionType)
                                        .FirstOrDefault(),
                                    LastTransactionAmount = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.Amount)
                                        .FirstOrDefault(),
                                    Penalty = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.Penality)
                                        .FirstOrDefault(),

                                    // ✅ Read Approval & Remarks from latest transaction
                                    Approval = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.TransactionType)
                                        .FirstOrDefault(),
                                    Remarks = _context.LoanTransactions
                                        .Where(t => t.LNAccountId == ln.LNAccountId)
                                        .OrderByDescending(t => t.TransactionDate)
                                        .Select(t => t.Remarks)
                                        .FirstOrDefault()
                                }).ToList();



            // Add all to model
            model.SavingsAccounts = savingsAccounts;
            model.FixedDeposits = fdAccounts;
            model.LoanAccounts = loanAccounts;

            return model;
        }


        public string UpdateCustomer(CustomerServiceModel customer)
        {
            var existing = _context.Customers.FirstOrDefault(c => c.CustomerId == customer.CustomerId);
            if (existing == null)
                return "Customer not found.";

            // Check for duplicates if needed
            if (_context.Customers.Any(c => c.PAN == customer.PAN && c.CustomerId != customer.CustomerId))
                return "PAN already exists.";
            if (_context.Customers.Any(c => c.PhoneNumber == customer.PhoneNumber && c.CustomerId != customer.CustomerId))
                return "Phone number already exists.";
            if (_context.Customers.Any(c => c.CustomerEmail == customer.CustomerEmail && c.CustomerId != customer.CustomerId))
                return "Email already exists.";

            existing.CustomerName = customer.CustomerName;
            existing.PhoneNumber = customer.PhoneNumber;
            existing.CustomerDOB = customer.CustomerDOB;
            existing.CustomerAddress = customer.CustomerAddress;
            existing.CustomerEmail = customer.CustomerEmail;
            existing.PAN = customer.PAN;
            existing.Approval = customer.Approval;

            _context.SaveChanges();
            return "Success";
        }

        public void DeleteCustomer(string customerId)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == customerId);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChanges();
            }
        }

        public string UpdatePassword(ChangePasswordModel model)
        {
            System.Diagnostics.Debug.WriteLine($"UserName: {model.UserName}");
            System.Diagnostics.Debug.WriteLine($"CurrentPassword: {model.CurrentPassword}");
            System.Diagnostics.Debug.WriteLine($"NewPassword: {model.NewPassword}");
            System.Diagnostics.Debug.WriteLine($"ConfirmPassword: {model.ConfirmPassword}");

            using (var context = new BankAccFDBEntities())
            {
                // Find the user
                var login = context.LoginDatas.FirstOrDefault(l => l.UserName == model.UserName);
                if (login == null)
                    return "User not found.";

                // Check current password
                if (login.UserPassword != model.CurrentPassword)
                    return "Current password is incorrect.";

                // Update password
                login.UserPassword = model.NewPassword; // Ideally, hash this
                context.SaveChanges();

                return "Password updated successfully!";
            }
        }

    }
}
