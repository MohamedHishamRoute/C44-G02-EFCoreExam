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
    internal class MemberLoansConfig : IEntityTypeConfiguration<MemberLoans>
    {
        public void Configure(EntityTypeBuilder<MemberLoans> builder)
        {
            builder.HasKey(M=> new {M.BookId , M.MemberId , M.LoanId});

            builder.HasOne(M => M.Book)
                   .WithMany(B => B.MemberLoans)
                   .HasForeignKey(M => M.BookId);

            builder.HasOne(M => M.Member)
                 .WithMany(M => M.MemberLoans)
                 .HasForeignKey(M => M.MemberId);

            builder.HasOne(M => M.Loan)
                 .WithMany(L => L.MemberLoans)
                 .HasForeignKey(M => M.LoanId);
        }
    }
}
