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
    internal class MemberConfig : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(nameof(Member.Name))
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(nameof(Member.Email))
                  .HasColumnType("varchar")
                  .HasMaxLength(100);

            builder.ToTable(M => M
                   .HasCheckConstraint("EmailCheck" , "[Email] like '_%@_%._%'"));

            builder.ToTable(M => M
                   .HasCheckConstraint("PhoneNumberCheck", "[PhoneNumber] like '01_________' and [PhoneNumber] not like '%[^0-9]%'"));

            builder.Property(nameof(Member.Address))
                 .HasColumnType("varchar")
                 .HasMaxLength(100);

            builder.Property(nameof(Member.MemberShipDate))
                   .HasDefaultValueSql("GetDate()");

            builder.Property(nameof(Member.Status))
                   .HasConversion(typeof(string))
                   .HasColumnType("varchar")
                   .HasMaxLength(20);
        }
    }
}
