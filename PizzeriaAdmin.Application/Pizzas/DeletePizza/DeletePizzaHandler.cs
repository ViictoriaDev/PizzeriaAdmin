using MediatR;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Pizzas.DeletePizza
{
    public class DeletePizzaHandler(IPizzaRepository repository
    ) : IRequestHandler<DeletePizzaCommand, DeletePizzaResponse>
    {
        public async Task<DeletePizzaResponse> Handle(DeletePizzaCommand request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException("Pizza não encontrada.");

            await repository.DeleteAsync(pizza);

            return new DeletePizzaResponse(pizza.Id, pizza.Name, pizza.Description, pizza.Price, pizza.IsAvailable);
        }
    }
}
