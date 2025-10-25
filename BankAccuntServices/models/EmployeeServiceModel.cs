using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class EmployeeServiceModel
    {
        public int EmployeeId { get; set; }
        [Required(ErrorMessage = "Employee Name is required")]
        [StringLength(20, ErrorMessage = "Employee Name cannot exceed 20 characters")]
        public string EmployeeName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(50, ErrorMessage = "Email cannot exceed 50 characters")]
        [RegularExpression(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$",
    ErrorMessage = "Email must be in the format 'example@domain.com'")]
        public string EmployeeEmail { get; set; }

        [Required(ErrorMessage = "Department is required")]
        [StringLength(6, ErrorMessage = "Department ID cannot exceed 6 characters")]
        [RegularExpression(@"^DEPT\d{2}$", ErrorMessage = "Department ID must start with 'DEPT' followed by 2 digits")]
        public string DepartmentId { get; set; }


        [Required(ErrorMessage = "Employee Type is required")]
        [RegularExpression("E|M", ErrorMessage = "Employee Type must be 'E' or 'M'")]
        public string EmpType { get; set; }

        //[Required(ErrorMessage = "Employee Role is required")]
        //[StringLength(20, ErrorMessage = "Role cannot exceed 20 characters")]
        //public string EmpRole { get; set; }

        [Required(ErrorMessage = "PAN is required")]
        [StringLength(8, MinimumLength = 8, ErrorMessage = "PAN must be exactly 8 characters")]
        [RegularExpression(@"^[A-Z]{4}\d{4}$", ErrorMessage = "PAN must start with 4 letters followed by 4 digits")]
        public string PAN { get; set; }


        // Approval is optional, default is YES
        [StringLength(3)]
        public string Approval { get; set; } = "PEN";
    }
}
