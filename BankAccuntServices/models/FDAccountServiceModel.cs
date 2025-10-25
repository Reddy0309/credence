using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class FDAccountServiceModel
    {
        public string FDAccountId { get; set; }
        public string CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal Amount { get; set; }
        public decimal ROI { get; set; }
        public decimal MaturityAmount { get; set; }
        public DateTime OpenDate { get; set; }
        public DateTime CloseDate { get; set; }
        public string AccountStatus { get; set; }
        public decimal? TimePeriod { get; set; }

        public List<FDTransactionServiceModel> Transactions { get; set; } = new List<FDTransactionServiceModel>();
    }
}
