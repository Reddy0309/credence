using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    internal class SavingsTransactionModel1
    {
        public int SBTransactionId { get; set; }
        public string SBAccountId { get; set; }
        public decimal Amount { get; set; }
        public string TransactionType { get; set; } // 'D' or 'W'

        public DateTime TransactionDate { get; set; }
        public string Remarks { get; set; }
    }
}
