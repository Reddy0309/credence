using BankAccountData;
using BankAccountProj.Models;
using BankAccuntServices;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace BankAccountProj.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerServices _customerService = new CustomerServices();
        private readonly SavingsAccountService _savingsService = new SavingsAccountService();
        private readonly FDAccountService fdService = new FDAccountService();
        private readonly LoanAccountService loanAccountService = new LoanAccountService();

        public ActionResult Dashboard()
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            var customerId = Session["UserID"]?.ToString();
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login", "Home");

            var model = _customerService.GetCustomerDashboard(customerId);
            if (model == null)
                return HttpNotFound("Customer not found.");

            return View(model);
        }

        public ActionResult Transactions()
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            string customerId = Session["UserID"].ToString();
            var account = _savingsService.GetAccountByCustomer(customerId);

            if (account == null)
            {
                TempData["Error"] = "No savings account found.";
                return View(new CustomerTransactionModel());
            }

            var model = new CustomerTransactionModel
            {
                CustomerId = customerId,
                SBAccountId = account.SBAccountId,
                Balance = account.Balance,
                Transactions = _savingsService.GetTransactions(account.SBAccountId)
            };

            return View(model);
        }

        // POST: Deposit / Withdraw
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Transactions(CustomerTransactionModel model)
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            var result = _savingsService.MakeTransaction(model.SBAccountId, model.Amount, model.TransactionType);

            TempData["Message"] = result.message;
            TempData["MessageType"] = result.success ? "success" : "danger";

            return RedirectToAction("Transactions");
        }

        public ActionResult FDList()
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            string customerId = Session["UserID"].ToString();
            var fds = fdService.GetCustomerFDs(customerId);
            return View(fds);
        }

        // POST: Foreclose FD
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForecloseFD(string fdAccountId)
        {
            try
            {
                var fd = fdService.ForecloseFD(fdAccountId);
                TempData["Message"] = $"FD {fd.FDAccountId} foreclosed successfully. Amount received: ₹{fd.MaturityAmount:N2}";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
            }
            return RedirectToAction("FDList");
        }

        // GET: NEFT Payment
        [HttpGet]
        public ActionResult NeftPayment()
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            string customerId = Session["UserID"]?.ToString();
            var account = _savingsService.GetAccountByCustomer(customerId);

            if (account == null)
            {
                TempData["Error"] = "You don’t have a Savings Account.";
                return RedirectToAction("Dashboard");
            }

            var model = new NeftPaymentModel
            {
                FromAccountId = account.SBAccountId
            };

            return View(model);
        }


        // POST: NEFT Payment
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult NeftPayment(NeftPaymentModel model)
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            if (!ModelState.IsValid)
                return View(model);

            string customerId = Session["UserID"]?.ToString();
            var fromAccount = _savingsService.GetAccountByCustomer(customerId);

            if (fromAccount == null)
            {
                TempData["Error"] = "You don’t have a valid Savings Account.";
                return RedirectToAction("Dashboard");
            }

            try
            {
                // Basic validation
                if (model.ToAccountId == fromAccount.SBAccountId)
                    throw new Exception("You cannot transfer to your own account.");

                if (!model.ToAccountId.StartsWith("SB"))
                    throw new Exception("Invalid Account ID. Must start with 'SB'.");

                if (model.Amount <= 0)
                    throw new Exception("Amount must be greater than zero.");

                var result = _savingsService.PerformNeftTransfer(fromAccount.SBAccountId, model.ToAccountId, model.Amount);

                if (result.success)
                {
                    TempData["Message"] = result.message;
                    TempData["MessageType"] = "success";
                    return RedirectToAction("Transactions");
                }
                else
                {
                    TempData["Error"] = result.message;
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = ex.Message;
            }

            return View(model);
        }


        // GET: Customer/EMIPayments
        public ActionResult EMIPayments()
        {
            if (Session["UserRole"]?.ToString() != "Customer")
                return RedirectToAction("Login", "Home");

            string customerId = Session["UserID"]?.ToString();
            if (string.IsNullOrEmpty(customerId))
                return RedirectToAction("Login", "Home");

            // Fetch all active loans
            var loans = loanAccountService.GetCustomerLoans(customerId); // implement in service
            return View(loans);
        }

        // GET: Customer/PayEMI/lnAccountId
        public ActionResult PayEMI(string lnAccountId)
        {
            if (string.IsNullOrEmpty(lnAccountId))
                return RedirectToAction("EMIPayments");

            var loan = loanAccountService.GetLoanById(lnAccountId, includeClosed: false);

            if (loan == null)
                return HttpNotFound($"Loan account '{lnAccountId}' not found or already closed.");

            return View(loan);
        }

        // POST: Customer/PayEMI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult PayEMI(string lnAccountId, decimal amount)
        {
            try
            {
                var updatedLoan = loanAccountService.PayEMI(lnAccountId, amount);

                TempData["Message"] = $"✅ EMI payment of ₹{amount:N2} successful!";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("EMIPayments");
        }


        [HttpGet]
        public ActionResult ChangePassword()
        {
            var userName = Session["UserName"]?.ToString();
            if (string.IsNullOrEmpty(userName))
                return RedirectToAction("Login", "Home");

            var model = new ChangePasswordModel
            {
                UserName = userName
            };
            return View(model);
        }



        [HttpPost]
        public ActionResult ChangePassword(ChangePasswordModel model)
        {
            System.Diagnostics.Debug.WriteLine($"UserName: {model.UserName}");
            System.Diagnostics.Debug.WriteLine($"CurrentPassword: {model.CurrentPassword}");
            System.Diagnostics.Debug.WriteLine($"NewPassword: {model.NewPassword}");
            System.Diagnostics.Debug.WriteLine($"ConfirmPassword: {model.ConfirmPassword}");

            if (model.NewPassword != model.ConfirmPassword)
            {
                ViewBag.PasswordMessage = "New password and confirm password do not match.";
                return View(model);
            }

            string resultMessage = _customerService.UpdatePassword(model);

            ViewBag.PasswordMessage = resultMessage;
            return View(model);
        }





    }
}