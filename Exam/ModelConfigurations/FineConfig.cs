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
    internal class FineConfig : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.Property(nameof(Fine.Amount))
                   .HasPrecision(6, 2);

            builder.Property(nameof(Fine.IssuedDate))
                   .HasDefaultValueSql("GetDate()");

            builder.Property(nameof(Fine.Status))
                   .HasConversion(typeof(string))
                   .HasColumnType("varchar")
                   .HasMaxLength(20);

            builder.HasOne(F => F.loan)
                   .WithOne(L => L.Fine)
                   .HasForeignKey<Fine>(F => F.LoanId);
        }
    }
}
