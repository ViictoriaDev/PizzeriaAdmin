using Microsoft.EntityFrameworkCore;
using PizzeriaAdmin.Domain.Pizzas;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Infrastructure.Context
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Pizza> Pizzas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}
