using Exam.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exam.ModelConfigurations
{
    internal class BookConfig : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(nameof(Book.Title))
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(nameof(Book.Price))
                   .HasPrecision(6, 2);

            builder.ToTable(B => B
                   .HasCheckConstraint("CheckYearRange" , "[PublicationYear] Between 1950 And Year(SysDateTime())"));

            builder.ToTable(B => B
                   .HasCheckConstraint("CheckAvailableCopies", "[AvailableCopies] <= [TotalCopies] "));

            builder.HasOne(B => B.Author)
                   .WithMany(A => A.Books)
                   .HasForeignKey(B => B.AuthId);

            builder.HasOne(B => B.Category)
                   .WithMany(C => C.Books)
                   .HasForeignKey(B=>B.CatId);
        }
    }
}
