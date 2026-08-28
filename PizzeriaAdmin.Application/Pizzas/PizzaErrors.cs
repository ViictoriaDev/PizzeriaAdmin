using PizzeriaAdmin.Application.Common.Results;

namespace PizzeriaAdmin.Application.Pizzas
{
    public static class PizzaErrors
    {
        public static Error NotFound(Guid id)
            => new("Pizza.NotFound", $"A pizza com o id '{id}' não foi encontrada.");

        public static Error DuplicateName(string name)
            => new("Pizza.DuplicateName", $"Já existe uma pizza cadastrada com o nome '{name}'.");
    }
}
