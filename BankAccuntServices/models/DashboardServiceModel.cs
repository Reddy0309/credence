using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class DashboardServiceModel
    {
        
            public int TotalEmployees { get; set; }
            public int TotalCustomers { get; set; }
            public int TotalFDAccounts { get; set; }
            public decimal TotalFDAmount { get; set; }
            public int TotalSavingsAccounts { get; set; }
            public decimal TotalSavingsBalance { get; set; }
            public int TotalLoanAccounts { get; set; }
            public decimal TotalLoanAmount { get; set; }
        

    }
}
