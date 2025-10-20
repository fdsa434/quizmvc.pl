using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using quizmvc.dl.models.productlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Configration.productconfifration
{
    public class productconfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasOne(p => p.cat).WithMany(p => p.prod).HasForeignKey(c => c.catid).OnDelete(DeleteBehavior.NoAction);
        }
    }
}
