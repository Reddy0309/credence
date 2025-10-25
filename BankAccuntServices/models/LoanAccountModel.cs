using BankAccountData;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankAccuntServices.models
{
    public class LoanAccountModel
    {
        public string LNAccountId { get; set; }
        public string CustomerId { get; set; }
        public decimal LoanAmount { get; set; }
        public DateTime StartDate { get; set; }
        public decimal TimePeriod { get; set; }  // in years
        public int MonthDueDate { get; set; }
        public decimal Interest { get; set; }
        public decimal TotalPayable { get; set; }
        public decimal DueAmount { get; set; }
        public decimal EMI { get; set; }

        // For input/display
        public string CustomerName { get; set; }
        public DateTime CustomerDOB { get; set; }
        public decimal MonthlyIncome { get; set; }

        public decimal? SBAccountBalance { get; internal set; }
        public string Remarks { get; set; }

        public List<LoanTransaction1> Transactions { get; set; } = new List<LoanTransaction1>();

    }

    [Table("LoanTransaction")]
    public class LoanTransaction1
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int LNTransactionId { get; set; }

        [Required]
        [StringLength(10)]
        [ForeignKey("LoanAccount")]
        public string LNAccountId { get; set; }

        [Column(TypeName = "decimal(15,2)")]
        public decimal? Amount { get; set; }

        [Required]
        [StringLength(10)]
        public string TransactionType { get; set; }

        [Column(TypeName = "date")]
        public DateTime? TransactionDate { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal? Penality { get; set; }

        [StringLength(255)]
        public string Remarks { get; set; }
        public decimal EMI { get; set; }

        // ✅ Navigation property (optional)
        public virtual LoanAccount LoanAccount { get; set; }


        
    }

}