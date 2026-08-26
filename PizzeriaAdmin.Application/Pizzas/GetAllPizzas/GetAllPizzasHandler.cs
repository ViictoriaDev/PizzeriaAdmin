using MediatR;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Pizzas.GetAllPizzas
{
    public class GetAllPizzasHandler(IPizzaRepository repository)
    : IRequestHandler<GetAllPizzasQuery, GetAllPizzasResponse>
    {
        public async Task<GetAllPizzasResponse> Handle(GetAllPizzasQuery request, CancellationToken ct)
    {
            var pizzas = await repository.GetAllAsync();

            var pizzasDto = pizzas.Select(pizza => new PizzaDto(
                pizza.Id,
                pizza.Name,
                pizza.Description,
                pizza.Price,
                pizza.IsAvailable
            ));

            return new GetAllPizzasResponse(pizzasDto);
    }
    }
}
