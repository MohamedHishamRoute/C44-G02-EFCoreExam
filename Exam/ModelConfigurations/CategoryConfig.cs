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
    internal class CategoryConfig : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(nameof(Category.Title))
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(nameof(Category.Description))
                  .HasColumnType("varchar")
                  .HasMaxLength(100);


        }
    }
}
