using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Services
{
    public class PizzaService(IPizzaRepository repository) : IPizzaService
    {
        public async Task EnsurePizzaNameIsUniqueAsync(string name, Guid? ignoredPizzaId = null)
        {
            var existingPizza = await repository.GetByNameAsync(name);

            if (existingPizza is null)
                return;

            if (ignoredPizzaId.HasValue && existingPizza.Id == ignoredPizzaId.Value)
                return;

            throw new InvalidOperationException("Já existe uma pizza cadastrada com esse nome");
        }
    }
}
