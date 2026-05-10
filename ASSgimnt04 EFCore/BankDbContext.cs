using ASSgimnt04_EFCore.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace ASSgimnt04_EFCore 
{
    internal class BankDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
               => optionsBuilder.UseSqlServer("Data Source=.;Initial Catalog=BankDB;Integrated Security=True;TrustServerCertificate=true;");

        public DbSet<CustomerAccount> CustomerAccounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CustomerAccount>().HasKey(ca => new { ca.CustomersID, ca.AccountsID });

            modelBuilder.Entity<CustomerAccount>().HasOne(ca => ca.Customers)
                .WithMany(c => c.CustomerAccounts)
                .HasForeignKey(ca => ca.CustomersID);

            modelBuilder.Entity<CustomerAccount>().HasOne(ca => ca.Accounts)
                .WithMany(a => a.CustomerAccounts)
                .HasForeignKey(ca => ca.AccountsID);


            modelBuilder.Entity<Manager>().HasData
                (new Manager { Id = 1, FullName = "Ahmed Anter", Email = "ahmed.gmail.com", PhoneNumber = "016887698", HireDate = "2025/8/8" }
                , new Manager { Id = 2, FullName = "John Doe", Email = "john.doe@gmail.com", PhoneNumber = "0123456789", HireDate = "2025/8/9" }
                , new Manager { Id = 3, FullName = "Jane Smith", Email = "jane.smith@gmail.com", PhoneNumber = "0987654321", HireDate = "2025/8/10" });
        }
    }
}