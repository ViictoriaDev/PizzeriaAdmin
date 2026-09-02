using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Pizzas.DeletePizza
{
    public class DeletePizzaHandler(IPizzaRepository repository
    ) : IRequestHandler<DeletePizzaCommand, Result<DeletePizzaResponse>>
    {
        public async Task<Result<DeletePizzaResponse>> Handle(DeletePizzaCommand request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id);

            if (pizza is null)
                return PizzaErrors.NotFound(request.Id);

            await repository.DeleteAsync(pizza);

            return new DeletePizzaResponse(
                pizza.Id,
                pizza.Name,
                pizza.Description,
                pizza.Price,
                pizza.Size,
                pizza.IsAvailable
                );
        }
    }
}
