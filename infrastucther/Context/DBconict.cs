using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using Domain.Entites;

namespace infrastucther.Context
{
    public class DBconict : Microsoft.EntityFrameworkCore.DbContext
    {
        public DBconict() { }
        public DBconict(DbContextOptions<DBconict> options) : base(options) { }

        public DbSet<roles> roles {  get; set; }
        public DbSet<Orders> Orders { get; set; }
        public DbSet<orderDetails> orderDetails { get; set; }
        public DbSet<transactions> transactions { get; set; }
        public DbSet<useres> useres { get; set; }
        public DbSet<prodacts> prodacts { get; set; }
        public DbSet<categories> categories { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<transactions>()
                .Property(t => t.amountOfDilivery)
                .HasPrecision(18, 2); // 18 total digits, 2 after the decimal
        }
    }
}
