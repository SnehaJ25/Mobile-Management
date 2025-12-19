using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace Mobile_Management.Models
{
    public class DatabaseContext:DbContext
    {
        public DatabaseContext() : base("Mobile")
        {

        }
        public DbSet<Register> Registers { get; set; }
        public DbSet<Login> Logins { get; set; }
        public DbSet<AddMobile> AddMobiles { get; set; }
        public DbSet<Company> Company { get; set; }
        public DbSet<Model> Model { get; set; }
        public DbSet<Customer> Customer { get; set; }
        public DbSet<Stock>Stocks { get; set; }
        public DbSet<Quantity> Quantity { get; set; }
        
    }

    
}