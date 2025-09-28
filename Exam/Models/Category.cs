using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Category : Identification
    {
        #region Table Columns
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        #endregion

        #region Nav Properties (Relations)
        public ICollection<Book>? Books { get; set; }
        #endregion
    }
}
