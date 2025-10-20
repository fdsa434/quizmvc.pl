using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quizmvc.dl.models.categorymodels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Configration.categoreyconfig
{
    public class Categoreyconfigration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
         
            builder.HasMany(p => p.prod).WithOne(p => p.cat).HasForeignKey(c => c.catid).OnDelete(DeleteBehavior.SetNull);
            builder.HasData(
            new Category { Id = 1, name = "Toys" },
            new Category { Id = 2, name = "Clothing" },
            new Category { Id = 3, name = "Furniture" },
            new Category { Id = 4, name = "Electronics" }
        );
        }
    }
}
