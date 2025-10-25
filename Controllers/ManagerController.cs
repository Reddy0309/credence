using BankAccountData;
using BankAccountProj.Models;
using BankAccuntServices;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Infrastructure;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Services.Description;

namespace BankAccountProj.Controllers
{
    public class ManagerController : Controller
    {
        private readonly EmployeeServices _employeeService = new EmployeeServices();
        private readonly CustomerServices _customerService = new CustomerServices();
        private readonly SavingsAccountService _savingsService = new SavingsAccountService();
        private readonly FDAccountService fDAccountService = new FDAccountService();
        private readonly LoanAccountService loanAccountService = new LoanAccountService();

        // GET: Manager
        public ActionResult Dashboard()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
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
                case "Employees":
                    var employees = _employeeService.GetAllEmployees();
                    return PartialView("_EmployeeDetails", employees);

                case "Customers":
                    var customers = _customerService.GetAllCustomers();
                    return PartialView("_CustomerDetails", customers);

                case "SavingsAccounts":
                    var savings = _savingsService.GetAllSavingsAccounts();
                    return PartialView("_SavingsDetails", savings);

                case "FDAccounts":
                    var fd = fDAccountService.GetAllFDAccounts();
                    return PartialView("_FDDetails", fd);

                case "LoanAccounts":
                    var loans = loanAccountService.GetAllLoanAccounts();
                    return PartialView("_LoanDetails", loans);

                default:
                    return Content("Invalid request");
            }
        }

        // Employees Partial View
        public ActionResult _EmployeeDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var employees = _employeeService.GetAllEmployees();
            return PartialView("_EmployeeDetails", employees);
        }

        // Customers Partial View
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

        // Loan Accounts Partial View
        public ActionResult _LoanDetails()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var loans = loanAccountService.GetAllLoanAccounts();
            return PartialView("_LoanDetails", loans);
        }


        public ActionResult ManageEmployees()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
            {
                return RedirectToAction("Login", "Home");
            }
            var employees = _employeeService.GetAllEmployees();
            var pendingApprovals = employees
               .Where(e => e.Approval != null && (e.Approval.ToUpper() == "PEN" || e.Approval.ToUpper() == "NO"))
               .ToList();

            ViewBag.PendingApprovals = pendingApprovals;
            return View(employees);
        }

        public ActionResult AddEmployee()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
            {
                return RedirectToAction("Login", "Home");
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddEmployee(EmployeeServiceModel model)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
            {
                return RedirectToAction("Login", "Home");
            }
            if (ModelState.IsValid)
            {
                // Call service
                string result = _employeeService.AddEmployee(model);

                if (result == "Success")
                {
                    TempData["Message"] = "Employee added successfully!";
                    return RedirectToAction("ManageEmployees");
                }
                else
                {
                    TempData["Error"] = result; // PAN already exists
                }
            }

            // Stay on the same AddEmployee page in all cases
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateEmployee(EmployeeServiceModel model)
        {
            System.Diagnostics.Debug.WriteLine($"Received ID: {model.EmployeeId}, Name: {model.EmployeeName}, Dept: {model.DepartmentId}");

            if (ModelState.IsValid)
            {
                // Call your service to update employee in DB
                var result = _employeeService.UpdateEmployee(model);
                if (result == "Success")
                    TempData["Message"] = "Employee updated successfully!";
                else
                    TempData["Error"] = result;
            }
            else
            {
                TempData["Error"] = "Invalid data submitted.";
            }
            return RedirectToAction("ManageEmployees");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateApprovalModal(List<EmployeeServiceModel> model)
        {
            if (model != null && model.Any())
            {
                foreach (var emp in model)
                {
                    if (!string.IsNullOrEmpty(emp.Approval))
                    {
                        _employeeService.UpdateApproval(emp.EmployeeId, emp.Approval.ToUpper());
                    }
                }

                TempData["Message"] = "Approvals updated successfully!";
            }
            else
            {
                TempData["Error"] = "No approvals were submitted.";
            }

            return RedirectToAction("ManageEmployees");
        }

        [HttpPost]
        public JsonResult DeleteEmployee(int id)
        {
            try
            {
                var employee = _employeeService.GetAllEmployees().FirstOrDefault(e => e.EmployeeId == id);
                if (employee == null)
                    return Json(new { success = false, message = "Employee not found." });

                _employeeService.DeleteEmployee(id);
                return Json(new { success = true, message = "Employee deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        public ActionResult ManageCustomers()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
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
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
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

        // POST: Update Customer
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCustomer(CustomerModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Invalid data submitted.";
                return RedirectToAction("ManageCustomers");
            }

            // Convert to Service Model
            var customerServiceModel = new CustomerServiceModel
            {
                CustomerId = model.CustomerId,
                CustomerName = model.CustomerName,
                PhoneNumber = model.PhoneNumber,
                CustomerDOB = model.CustomerDOB,
                CustomerAddress = model.CustomerAddress,
                CustomerEmail = model.CustomerEmail,
                PAN = model.PAN?.ToUpper(),
                Approval = model.Approval // optional if you want to allow updating approval here
            };

            var result = _customerService.UpdateCustomer(customerServiceModel); // you'll implement this in service

            if (result == "Success")
                TempData["Message"] = "Customer updated successfully!";
            else
                TempData["Error"] = result;

            return RedirectToAction("ManageCustomers");
        }

        // POST: Delete Customer
        [HttpPost]
        public JsonResult DeleteCustomer(string id)
        {
            try
            {
                var customer = _customerService.GetAllCustomers().FirstOrDefault(c => c.CustomerId == id);
                if (customer == null)
                    return Json(new { success = false, message = "Customer not found." });

                _customerService.DeleteCustomer(id); // implement in service
                return Json(new { success = true, message = "Customer deleted successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error: " + ex.Message });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateCustomerApprovalModal(List<CustomerServiceModel> pendingCustomers)
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
            {
                return RedirectToAction("Login", "Home");
            }
            if (pendingCustomers != null && pendingCustomers.Any())
            {
                foreach (var customer in pendingCustomers)
                {
                    if (!string.IsNullOrEmpty(customer.Approval))
                    {
                        _customerService.UpdateApproval(customer.CustomerId, customer.Approval.ToUpper());
                    }
                }
                TempData["Message"] = "Customer approvals updated successfully!";
            }
            else
            {
                TempData["Error"] = "No approvals were submitted.";
            }

            return RedirectToAction("ManageCustomers");
        }

        public ActionResult OpenFDAccount()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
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
                ViewBag.Message = ViewBag.creator+"==="+ex.Message;
                ViewBag.MessageType = "danger";
                return View();
            }
        }

        [HttpGet]
        public ActionResult CloseFDAccount()
        {
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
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
            if (Session["UserRole"] == null || Session["UserRole"].ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var fds = fDAccountService.GetAllFDAccounts();
            return View(fds);
        }



       


        // GET: OpenSavingsAccount
        public ActionResult OpenSavingsAccount()
        {
            if (Session["UserRole"]?.ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var eligibleCustomers = _savingsService.GetEligibleCustomers();
            return View(eligibleCustomers); // Pass to view
        }

        // POST: OpenSavingsAccount
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult OpenSavingsAccount(string customerId, decimal openingAmount)
        {
            if (Session["UserRole"]?.ToString() != "Manager")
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
            if (Session["UserRole"]?.ToString() != "Manager")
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

        [HttpGet]
        public ActionResult OpenLoanAccount()
        {
            if (Session["UserRole"]?.ToString() != "Manager")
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

        public ActionResult PendingLoans()
        {
            if (Session["UserRole"]?.ToString() != "Manager")
                return RedirectToAction("Login", "Home");

            var pendingLoans = loanAccountService.GetPendingLoanRequests();
            return View(pendingLoans);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult UpdateLoanStatus(string lnAccountId, string action, string rejectionReason)
        {
            try
            {
                int managerId = Convert.ToInt32(Session["UserID"]);
                System.Diagnostics.Debug.WriteLine("=== UpdateLoanStatus Called ===");
                System.Diagnostics.Debug.WriteLine($"lnAccountId: {lnAccountId}");
                System.Diagnostics.Debug.WriteLine($"action: {action}");
                System.Diagnostics.Debug.WriteLine($"rejectionReason: {rejectionReason ?? "NULL"}");


                if (string.IsNullOrEmpty(lnAccountId))
                    throw new Exception("Loan Account ID is required.");

                if (action.Equals("Sanctioned", StringComparison.OrdinalIgnoreCase))
                {
                    // Sanction loan
                    loanAccountService.UpdateLoanStatus(lnAccountId, "Active", "Sanctioned");
                }
                else if (action.Equals("Rejected", StringComparison.OrdinalIgnoreCase))
                {
                    if (string.IsNullOrWhiteSpace(rejectionReason))
                        rejectionReason = "Loan rejected by manager"; // default remark

                    // Reject loan and save remarks
                    loanAccountService.UpdateLoanStatus(lnAccountId, "Closed", "Rejected", rejectionReason);
                }

                TempData["Message"] = $"Loan {lnAccountId} has been {action} successfully!";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error: {ex.Message}";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("PendingLoans");
        }


        [HttpGet]
        public ActionResult CloseLoanAccount()
        {
            if (Session["UserRole"]?.ToString() != "Manager")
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