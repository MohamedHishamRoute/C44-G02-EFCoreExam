using Exam.Models.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Loan : Identification
    {
        #region Table Columns
        public DateOnly LoanDate {  get; set; }
        public LoanStatus status { get; set; }
        #endregion

        #region Nav Properties (Relations)
        public Fine? Fine { get; set; }
        public ICollection<MemberLoans> MemberLoans { get; set; } = null!;
        #endregion
    }
}
