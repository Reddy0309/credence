using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using BankAccountData;
using BankAccountProj.Models;
using BankAccuntServices;
namespace BankAccountProj.Controllers
{
    public class HomeController : Controller
    {
        private readonly LoginService _loginService = new LoginService();
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }
        [HttpPost]
        public ActionResult Login(LoginModel model)
        {
            if (ModelState.IsValid)
            {
                var user = _loginService.ValidateUser(model.UserName, model.UserPassword);
                if (user != null)
                {
                    Session["UserName"] = user.UserName;
                    Session["UserRole"] = user.UserRole;
                    Session["UserID"] = user.ID;
                    // Redirect based on role 
                    if (user.UserRole == "Manager")
                        return RedirectToAction("Dashboard", "Manager");
                    else if (user.UserRole == "EmployeeLoan")
                        return RedirectToAction("Dashboard", "EmployeeLoan");
                    else if (user.UserRole == "EmployeeDeposit")
                        return RedirectToAction("Dashboard", "EmployeeDeposit");
                    else
                        return RedirectToAction("Dashboard", "Customer");
                }
                ViewBag.Error = "Invalid username or password.";
            }
            return View(model);
        }
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Login");
        }
    }
}