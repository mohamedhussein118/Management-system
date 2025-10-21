using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace case_one.Data
{
    internal class Context :DbContext
    {
        public Context(DbContextOptions options):base (options)
        {
            
        }
        public Context()
        {
            
        }
       public DbSet<users> users { get; set; }
        public DbSet<tasks> tasks { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=COM170-LAB3\\SQLEXPRESS;Initial Catalog=Management_system11;Integrated Security=True;Trust Server Certificate=True");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<tasks>()
                .HasOne(x => x.users)
                .WithMany(a => a.Tasks)
                .HasForeignKey(t => t.EmployeeId);
          
        }



    }
}
