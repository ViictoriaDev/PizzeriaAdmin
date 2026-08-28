using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Application.Pizzas;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Services
{
    public class PizzaService(IPizzaRepository repository) : IPizzaService
    {
        public async Task<Result> EnsurePizzaNameIsUniqueAsync(string name, Guid? pizzaIdToIgnore = null)
        {
            var existingPizza = await repository.GetByNameAsync(name);

            if (existingPizza is null)
                return Result.Success();

            if (pizzaIdToIgnore.HasValue && existingPizza.Id == pizzaIdToIgnore.Value)
                return Result.Success();

            return PizzaErrors.DuplicateName(name);
        }
    }
}
