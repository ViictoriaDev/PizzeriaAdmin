using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace PizzeriaAdmin.Domain.Pizzas
{
    public class Pizza : Entity
    {
        public string Name { get; private set; }
        public string Description { get; private set; }
        public decimal Price { get; private set; }
        public bool IsAvailable { get; private set; }

        private Pizza()
        {
            Name = string.Empty;
            Description = string.Empty;
        }

        public Pizza(string name, string description, decimal price, bool isAvailable)
        {
            Validate(name, description, price);

            Name = name;
            Description = description;
            Price = price;
            IsAvailable = isAvailable;
        }

        public void Update(string name, string description, decimal price, bool isAvailable)
        {
            Validate(name, description, price);

            Name = name;
            Description = description;
            Price = price;
            IsAvailable = isAvailable;

            SetUpdatedAt();
        }

        public void MarkAsAvailable()
        {
            IsAvailable = true;
            SetUpdatedAt();
        }

        public void MarkAsUnavailable()
        {
            IsAvailable = false;
            SetUpdatedAt();
        }

        public static void Validate(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("O nome da pizza é obrigatório.", nameof(name));

            if (name.Length > 100)
                throw new ArgumentException("O nome da pizza deve ter no máximo 100 caracteres", nameof(name));

            if (string.IsNullOrWhiteSpace(description))
                throw new ArgumentException("A descrição da pizza é obrigatória");

            if (description.Length > 500)
                throw new ArgumentException("A descrição da pizza deve ter no máximo 500 caracteres.", nameof(description));

            if (price <= 0)
                throw new ArgumentException("O preço da pizza deve ser maior que zero.", nameof(price));
        }
    }
}
