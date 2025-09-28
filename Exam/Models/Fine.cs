using Exam.Models.Enums;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Fine : Identification
    {
        #region Table Columns
        public decimal Amount { get; set; }
        public DateOnly IssuedDate { get; set; }
        public DateOnly? PaidDate { get; set; } = null!;
        public FineStatus Status { get; set; }
        public int LoanId { get; set; } //Fk To Loan
        #endregion

        #region Nav Properties (Relations)
        public Loan loan { get; set; } = null!;
        #endregion
    }
}
