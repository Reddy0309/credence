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
    public class EmployeeLoanController : Controller
    {
        private readonly CustomerServices _customerService;
        private readonly FDAccountService fDAccountService;
        private readonly LoanAccountService loanAccountService;
        public EmployeeLoanController()
        {
            _customerService = new CustomerServices();
            fDAccountService = new FDAccountService();
            loanAccountService = new LoanAccountService();
        }
        // GET: EmployeeLoan
        public ActionResult Dashboard()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeLoan")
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
                case "LoanAccounts":
                    var loans = loanAccountService.GetAllLoanAccounts();
                    return PartialView("_LoanDetails", loans);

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
        public ActionResult _LoanDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var loans = loanAccountService.GetAllLoanAccounts();
            return PartialView("_LoanDetails", loans);
        }


        public ActionResult ManageCustomers()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeLoan" )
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
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "EmployeeLoan")
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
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

        [HttpGet]
        public ActionResult OpenLoanAccount()
        {
            if (Session["UserRole"]?.ToString() != "EmployeeLoan")
                return RedirectToAction("Login", "Home");

            ViewBag.Customers = loanAccountService.GetApprovedCustomers();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OpenLoanAccount(string CustomerId, decimal LoanAmount, decimal MonthlyIncome, decimal TimePeriod)
        {
            try
            {
                int managerId = Convert.ToInt32(Session["UserID"]);
                var result = loanAccountService.CreateLoanAccount(CustomerId, LoanAmount, MonthlyIncome, TimePeriod, managerId);

                TempData["Message"] = $"✅ Loan Account {result.LNAccountId} opened successfully! EMI: ₹{result.EMI:N2} | ROI: {result.Interest}%";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("OpenLoanAccount");
        }

        [HttpGet]
        public ActionResult CloseLoanAccount()
        {
            if (Session["UserRole"]?.ToString() != "EmployeeLoan")
                return RedirectToAction("Login", "Home");

            try
            {
                var loans = loanAccountService.GetClosableLoans();
                return View(loans);
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
                return View(new List<LoanAccount>());
            }
        }

        // ✅ POST: Close a specific loan
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CloseLoanAccount(string lnAccountId)
        {
            try
            {
                string managerId = Session["UserID"]?.ToString() ?? "System";

                loanAccountService.CloseLoan(lnAccountId, managerId);

                TempData["Message"] = $"✅ Loan account {lnAccountId} closed successfully.";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = ex.Message;
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("CloseLoanAccount");
        }
    }
}