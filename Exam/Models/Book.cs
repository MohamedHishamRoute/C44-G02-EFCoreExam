using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.Models
{
    internal class Book : Identification
    {
        #region Table Columns
        public string Title { get; set; } = null!;    
        public decimal Price { get; set; }        
        public int PublicationYear { get; set; }
        public int AvailableCopies {  get; set; }     
        public int TotalCopies { get; set; }
        public int AuthId { get; set; } //fk to author
        public int CatId { get; set; } //fk to Category
        #endregion

        #region Nav Properties (Relations)
        public Author Author { get; set; } = null!;

        public Category Category { get; set; } = null!;

        public ICollection<MemberLoans>? MemberLoans { get; set; }
        #endregion

    }
}
