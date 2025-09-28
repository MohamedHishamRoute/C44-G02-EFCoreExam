using Exam.Models.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Member : Identification
    {
        #region Table Columns
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateOnly MemberShipDate { get; set; } 

        public MemberStatus Status { get; set; }
        #endregion

        #region Nav Properties (Relations)
        public ICollection<MemberLoans>? MemberLoans { get; set; }
        #endregion
    }
}
