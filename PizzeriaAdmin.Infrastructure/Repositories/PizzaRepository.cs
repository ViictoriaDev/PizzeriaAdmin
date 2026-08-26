using Microsoft.EntityFrameworkCore;
using PizzeriaAdmin.Domain.Pizzas;
using PizzeriaAdmin.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Infrastructure.Repositories
{
    public class PizzaRepository(AppDbContext context) : IPizzaRepository
    {
        public async Task<Pizza?> GetByIdAsync(Guid id)
        {
            return await context.Pizzas
                .FirstOrDefaultAsync(pizza => pizza.Id == id);
        }

        public async Task<IEnumerable<Pizza>> GetAllAsync()
        {
            return await context.Pizzas
                .OrderBy(pizza => pizza.Name)
                .ToListAsync();
        }

        public async Task<Pizza?> GetByNameAsync(string name)
        {
            return await context.Pizzas
                .FirstOrDefaultAsync(pizza => pizza.Name == name);
        }

        public async Task AddAsync(Pizza pizza)
        {
            await context.Pizzas.AddAsync(pizza);
            await context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Pizza pizza)
        {
            context.Pizzas.Update(pizza);
            await context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Pizza pizza)
        {
            context.Pizzas.Remove(pizza);
            await context.SaveChangesAsync();
        }
    }
}
