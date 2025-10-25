using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class FDTransactionServiceModel
    {
        public int FDTransactionId { get; set; }         
        public string FDAccountId { get; set; }          
        public DateTime TransactionDate { get; set; }   
        public string TransactionType { get; set; }  
        public decimal? TransactionAmount { get; set; } 
        public string PerformedBy { get; set; }
    }
}
