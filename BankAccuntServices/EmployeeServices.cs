using BankAccountData;
using BankAccuntServices.models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BankAccuntServices
{
    public class EmployeeServices
    {
        private readonly BankAccFDBEntities _context;

        public EmployeeServices()
        {
            _context = new BankAccFDBEntities();
        }

        public List<EmployeeServiceModel> GetAllEmployees()
        {
            var employees = (
                from e in _context.Employees
                join d in _context.Departments on e.DepartmentId equals d.DepartmentId
                select new EmployeeServiceModel
                {
                    EmployeeId = e.EmployeeId,
                    EmployeeName = e.EmployeeName,
                    EmployeeEmail = e.EmployeeEmail,
                    DepartmentId = d.DepartmentId,
                    EmpType = e.EmpType,
                    
                    PAN = e.PAN,
                    Approval = e.Approval,
                }
            ).ToList();

            return employees;
        }

        public string AddEmployee(EmployeeServiceModel emp)
        {
            // Convert PAN to uppercase
            emp.PAN = emp.PAN?.ToUpper();

            // Check PAN uniqueness
            bool panExists = _context.Employees.Any(e => e.PAN == emp.PAN);
            if (panExists)
            {
                return "PAN already exists. Employee cannot be added with same PAN.";
            }

            
            var newEmp = new Employee
            {
                EmployeeName = emp.EmployeeName,
                EmployeeEmail = emp.EmployeeEmail,
                DepartmentId = emp.DepartmentId,
                EmpType = emp.EmpType,
                PAN = emp.PAN,
                EmpRole="EmployeeLoan",
                Approval = emp.Approval ?? "PEN"
            };

            _context.Employees.Add(newEmp);
            try
            {
                _context.SaveChanges();
            }
            catch (System.Data.Entity.Validation.DbEntityValidationException ex)
            {
                foreach (var eve in ex.EntityValidationErrors)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"Entity of type \"{eve.Entry.Entity.GetType().Name}\" in state \"{eve.Entry.State}\" has validation errors:");

                    foreach (var ve in eve.ValidationErrors)
                    {
                        System.Diagnostics.Debug.WriteLine($"- Property: {ve.PropertyName}, Error: {ve.ErrorMessage}");
                    }
                }

                throw; // Optional: rethrow to stop execution
            }



            return "Success";
        }

        public void UpdateApproval(int employeeId, string approval)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (emp != null)
            {
                emp.Approval = approval;
                _context.SaveChanges();
            }
        }

        public string UpdateEmployee(EmployeeServiceModel empModel)
        {
            try
            {
                var emp = _context.Employees.FirstOrDefault(e => e.EmployeeId == empModel.EmployeeId);
                if (emp == null)
                    return "Employee not found.";

                emp.EmployeeName = empModel.EmployeeName;
                emp.EmployeeEmail = empModel.EmployeeEmail;
                emp.DepartmentId = empModel.DepartmentId;
                emp.EmpType = empModel.EmpType;
                emp.PAN = empModel.PAN;
                
                if (!string.IsNullOrEmpty(empModel.Approval))
                    emp.Approval = empModel.Approval;

                _context.SaveChanges();
                return "Success";
            }
            catch (Exception ex)
            {
                return "Error: " + ex.Message;
            }
        }

        public string DeleteEmployee(int employeeId)
        {
            var emp = _context.Employees.FirstOrDefault(e => e.EmployeeId == employeeId);
            if (emp == null)
                return "Employee not found.";

            _context.Employees.Remove(emp);
            _context.SaveChanges();
            return "Success";
        }


    }
}
