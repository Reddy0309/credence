using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class SavingsAccountServiceModel
    {
        public string SBAccountId { get; set; }      
        public string CustomerId { get; set; }       
        public string CustomerName { get; set; }     
        public decimal Balance { get; set; }         
        public DateTime? OpenDate { get; set; }      
        public DateTime? CloseDate { get; set; }     
        public string AccountStatus { get; set; }
        public List<SavingsTransactionModel> Transactions { get; set; } = new List<SavingsTransactionModel>();
    }
}
