using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Author : Identification
    {
        #region Table Columns
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateOnly DateOfBirth { get; set; }
        #endregion

        #region Nav Properties (Relations)
        public ICollection<Book>? Books { get; set; } 
        #endregion
    }
}
