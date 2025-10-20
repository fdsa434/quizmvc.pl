using Microsoft.EntityFrameworkCore;
using quizmvc.dl.models.categorymodels;
using quizmvc.dl.models.productlayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace quizmvc.dl.Context
{
    public class DBcontextquiz:DbContext
    {
        public DBcontextquiz(DbContextOptions<DBcontextquiz>c):base(c)
        {

        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly((typeof(DBcontextquiz).Assembly));
        }
        public DbSet<Product> products { get; set; }
        public DbSet<Category> categories { get; set; }

    }
}
