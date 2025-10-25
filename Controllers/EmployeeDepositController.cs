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
    public class EmployeeDepositController : Controller
    {
        private readonly CustomerServices _customerService;
        private readonly FDAccountService fDAccountService;
        private readonly SavingsAccountService _savingsService;
        public EmployeeDepositController()
        {
            _customerService = new CustomerServices();
            fDAccountService = new FDAccountService();
            _savingsService = new SavingsAccountService();
        }
        // GET: EmployeeDeposit
        public ActionResult Dashboard()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
            {
                return RedirectToAction("Login", "Home");
            }
            var dashService = new DashService(); // instantiate the service
            var summary = dashService.GetSummary(); // get the summary
            return View(summary);
        }

        public ActionResult GetDetails(string type)
        {
            switch (type)
            {
               
                case "Customers":
                    var customers = _customerService.GetAllCustomers();
                    return PartialView("_CustomerDetails", customers);

                case "SavingsAccounts":
                    var savings = _savingsService.GetAllSavingsAccounts();
                    return PartialView("_SavingsDetails", savings);

                case "FDAccounts":
                    var fd = fDAccountService.GetAllFDAccounts();
                    return PartialView("_FDDetails", fd);

                default:
                    return Content("Invalid request");
            }
        }
        public ActionResult _CustomerDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var customers = _customerService.GetAllCustomers();
            return PartialView("_CustomerDetails", customers);
        }

        // Savings Accounts Partial View
        public ActionResult _SavingsDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var savings = _savingsService.GetAllSavingsAccounts();
            return PartialView("_SavingsDetails", savings);
        }

        // FD Accounts Partial View
        public ActionResult _FDDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var fdAccounts = fDAccountService.GetAllFDAccounts();
            return PartialView("_FDDetails", fdAccounts);
        }

        public ActionResult ManageCustomers()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
            {
                return RedirectToAction("Login", "Home");
            }
            var customers = _customerService.GetAllCustomers();

            var pendingApprovals = customers
                .Where(c => c.Approval != null &&
                           (c.Approval.ToUpper() == "PEN" || c.Approval.ToUpper() == "NO"))
                .ToList();

            ViewBag.PendingApprovals = pendingApprovals;
            return View(customers);

        }

        // GET: AddCustomer
        public ActionResult AddCustomer()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
            {
                return RedirectToAction("Login", "Home");
            }
            return View(new CustomerModel());
        }

        // POST: AddCustomer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddCustomer(CustomerModel model)
        {
            if (!ModelState.IsValid)
            {
                // Validation failed on UI
                return View(model);
            }

            // Convert to Service Model
            if (ModelState.IsValid)
            {
                var customerServiceModel = new CustomerServiceModel
                {
                    CustomerId = model.CustomerId,
                    CustomerName = model.CustomerName,
                    PhoneNumber = model.PhoneNumber,
                    CustomerDOB = model.CustomerDOB,
                    CustomerAddress = model.CustomerAddress,
                    CustomerEmail = model.CustomerEmail,
                    PAN = model.PAN?.ToUpper(),
                    Approval = "PEN"
                };

                var result = _customerService.AddCustomer(customerServiceModel);

                if (result.success)
                {
                    TempData["Message"] = result.message;
                    return RedirectToAction("ManageCustomers");
                }
                else
                {
                    TempData["Error"] = result.message; // PAN already exists or other error
                }
            }

            return View(model);
        }

        // GET: OpenSavingsAccount
        public ActionResult OpenSavingsAccount()
        {
            if (Session["UserRole"]?.ToString() != "EmployeeDeposit")
                return RedirectToAction("Login", "Home");

            var eligibleCustomers = _savingsService.GetEligibleCustomers();
            return View(eligibleCustomers); // Pass to view
        }

        // POST: OpenSavingsAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OpenSavingsAccount(string customerId, decimal openingAmount)
        {
            if (Session["UserRole"]?.ToString() != "EmployeeDeposit")
                return RedirectToAction("Login", "Home");

            int createdBy = Convert.ToInt32(Session["UserId"]); // Manager ID
            int result = _savingsService.CreateNewSavingsAccount(customerId, openingAmount, createdBy);

            if (result == 1)
                TempData["Message"] = "Savings account created successfully!";
            else
                TempData["Error"] = "Failed to create savings account. Check rules.";

            return RedirectToAction("OpenSavingsAccount");
        }

        [HttpGet]
        public ActionResult CloseSavingsAccount()
        {
            if (Session["UserRole"]?.ToString() != "EmployeeDeposit")
                return RedirectToAction("Login", "Home");
            var service = new SavingsAccountService();
            var model = service.GetActiveSavingsAccounts();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CloseSavingsAccount(string accountId)
        {
            var service = new SavingsAccountService();
            bool success = service.CloseSavingsAccount(accountId);

            if (success)
                TempData["SuccessMessage"] = "Account closed successfully!";
            else
                TempData["ErrorMessage"] = "Failed to close account.";

            return RedirectToAction("CloseSavingsAccount");
        }



        public ActionResult OpenFDAccount()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        // POST: Open FD Account
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OpenFDAccount(string CustomerId, decimal Amount, int DurationYears)
        {
            try
            {
                var createdBy = Session["UserId"].ToString();
                ViewBag.creator = createdBy;
                var fd = fDAccountService.CreateFDAccount(CustomerId, Amount, DurationYears, createdBy);

                ViewBag.Message = $"FD Account created successfully for {fd.CustomerName}.";
                ViewBag.MessageType = "success";

                return View(fd);
            }
            catch (Exception ex)
            {
                ViewBag.Message = ViewBag.creator + "===" + ex.Message;
                ViewBag.MessageType = "danger";
                return View();
            }
        }

        [HttpGet]
        public ActionResult CloseFDAccount()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
            {
                return RedirectToAction("Login", "Home");
            }

            // Get all ACTIVE FD accounts (eligible for closure)
            var activeFDs = fDAccountService.GetAllFDAccounts()
                             .Where(fd => fd.AccountStatus.Equals("Active", StringComparison.OrdinalIgnoreCase))
                             .ToList();

            if (!activeFDs.Any())
            {
                ViewBag.Message = "No active Fixed Deposit accounts available for closure.";
                ViewBag.MessageType = "info";
            }

            return View(activeFDs);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CloseFDAccount(string fdAccountId)
        {
            try
            {
                var managerId = Session["UserID"]?.ToString();
                var updatedFD = fDAccountService.CloseFDAccount(fdAccountId, managerId);

                TempData["Message"] = $"FD Account {fdAccountId} closed successfully. ₹{updatedFD.MaturityAmount:N2} paid to customer.";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
            }

            // Redirect back to the FD list to reflect changes dynamically
            return RedirectToAction("FDAccList");
        }



        public ActionResult FDAccList()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeDeposit")
                return RedirectToAction("Login", "Home");

            var fds = fDAccountService.GetAllFDAccounts();
            return View(fds);
        }
    }
}