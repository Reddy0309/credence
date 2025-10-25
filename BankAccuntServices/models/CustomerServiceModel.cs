using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class CustomerServiceModel
    {
        [Required]
        [RegularExpression(@"^MLA\d{5}$", ErrorMessage = "Customer ID must start with 'MLA' followed by 5 digits.")]
        [StringLength(8, MinimumLength = 8)]
        public string CustomerId { get; set; }

        [Required(ErrorMessage = "Customer name is required")]
        [StringLength(50, ErrorMessage = "Customer name cannot exceed 50 characters")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "Phone number is required")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "Phone number must be 10 digits")]
        public string PhoneNumber { get; set; }

        [DataType(DataType.Date)]
        public DateTime? CustomerDOB { get; set; }

        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        public string CustomerAddress { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email address")]
        [StringLength(50, ErrorMessage = "Email cannot exceed 50 characters")]
        public string CustomerEmail { get; set; }

        [Required(ErrorMessage = "PAN is required")]
        [RegularExpression(@"^[A-Z]{4}\d{4}$", ErrorMessage = "PAN must start with 4 letters followed by 4 digits")]
        [StringLength(8, MinimumLength = 8)]
        public string PAN { get; set; }

        [StringLength(3)]
        public string Approval { get; set; } = "PEN"; // Default approval
    }
}
