using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PizzeriaAdmin.Domain.Pizzas;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Infrastructure.Mappings
{
    public class PizzaMapping : IEntityTypeConfiguration<Pizza>
    {
        public void Configure(EntityTypeBuilder<Pizza> builder)
        {
            builder.ToTable("PIZZAS");

            builder.HasKey(pizza => pizza.Id);

            builder.Property(pizza => pizza.Id)
                .HasColumnName("ID")
                .IsRequired();

            builder.Property(pizza => pizza.Name)
                .HasColumnName("NAME")
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(pizza => pizza.Description)
                .HasColumnName("DESCRIPTION")
                .HasMaxLength(500)
                .IsRequired();

            builder.Property(pizza => pizza.Price)
                .HasColumnName("PRICE")
                .HasPrecision(10, 2)
                .IsRequired();

            builder.Property(pizza => pizza.Size)
                .HasColumnName("SIZE")
                .HasConversion<int>()
                .HasColumnType("NUMBER(10)")
                .IsRequired();

            builder.Property(pizza => pizza.IsAvailable)
                .HasColumnName("IS_AVAILABLE")
                .HasConversion<int>()
                .IsRequired();

            builder.Property(pizza => pizza.CreatedAt)
                .HasColumnName("CREATED_AT")
                .IsRequired();

            builder.Property(pizza => pizza.UpdatedAt)
                .HasColumnName("UPDATED_AT");
        }
    }
}
