using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMenu.Domain.Pizzas
{
    public interface IPizzaRepository
    {
        Task<Pizza?> GetByIdAsync(Guid id);
        Task<Pizza?> GetByNameAsync(string name);
        Task<IEnumerable<Pizza>> GetAllAsync();
        Task AddAsync(Pizza pizza);
        Task UpdateAsync(Pizza pizza);
        Task DeleteAsync(Pizza pizza);
    }
}
