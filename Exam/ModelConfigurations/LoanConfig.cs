using Exam.Models;
using Exam.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.ModelConfigurations
{
    internal class LoanConfig : IEntityTypeConfiguration<Loan>
    {
        public void Configure(EntityTypeBuilder<Loan> builder)
        {
            builder.Property(nameof(Loan.LoanDate))
                   .HasDefaultValueSql("GetDate()");


            builder.Property(nameof(Loan.status))
                   .HasConversion(typeof(string))
                   .HasColumnType("varchar")
                   .HasMaxLength(20);
        }
    }
}
