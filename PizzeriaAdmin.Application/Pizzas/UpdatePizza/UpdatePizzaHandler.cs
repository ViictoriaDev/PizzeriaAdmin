using MediatR;
using PizzeriaAdmin.Application.Services;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Pizzas.UpdatePizza
{
    public class UpdatePizzaHandler(
        IPizzaRepository repository,
        IPizzaService service)
        : IRequestHandler<UpdatePizzaCommand, UpdatePizzaResponse>
    {
        public async Task<UpdatePizzaResponse> Handle(UpdatePizzaCommand request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException("Pizza não encontrada.");

            await service.EnsurePizzaNameIsUniqueAsync(request.Name, request.Id);

            pizza.Update(
                request.Name,
                request.Description,
                request.Price,
                request.IsAvailable
            );

            await repository.UpdateAsync(pizza);

            return new UpdatePizzaResponse(pizza.Id, pizza.Name, pizza.Description, pizza.Price, pizza.IsAvailable);
        }
    }
} 
