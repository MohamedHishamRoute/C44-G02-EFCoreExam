using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class MemberLoans
    {
        #region Table Columns
        public int BookId { get; set; } //Fk to book
        public int MemberId { get; set; } //Fk to member
        public int LoanId { get; set; } //Fk to loan
        public DateOnly DueDate { get; set; }
        public DateOnly? ReturnDate { get; set; } = null!;
        #endregion

        #region Nav Properties (Relations)
        public Book Book { get; set; } = null!;
        public Member Member { get; set; } = null!;
        public Loan Loan { get; set; } = null!;
        #endregion
    }
}
