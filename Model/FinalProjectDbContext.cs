using Microsoft.EntityFrameworkCore;
using Model.DomainModel;
using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class FinalProjectDbContext : DbContext
    {
        public FinalProjectDbContext(DbContextOptions options) : base(options)
        {
        }
        public FinalProjectDbContext() 
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=.\\SQLSERVER2017;Initial Catalog=FinalProjectDb;" +
" Integrated Security=True;MultipleActiveResultSets=True;Encrypt=False");
           
        }
        public DbSet<Person> Persons { get; set; }      
        public DbSet<Product> Products { get; set; } 
    }
}
