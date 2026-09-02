using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Application.Services;
using PizzeriaAdmin.Domain.Pizzas;

namespace PizzeriaAdmin.Application.Pizzas.UpdatePizza
{
    public class UpdatePizzaHandler(
        IPizzaRepository repository,
        IPizzaService service)
        : IRequestHandler<UpdatePizzaCommand, Result<UpdatePizzaResponse>>
    {
        public async Task<Result<UpdatePizzaResponse>> Handle(UpdatePizzaCommand request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id);

            if (pizza is null)
                return PizzaErrors.NotFound(request.Id);

            var nameValidation = await service.EnsurePizzaNameIsUniqueAsync(request.Name, request.Id);

            if (nameValidation.IsFailure)
                return nameValidation.Error!;

            pizza.Update(
                request.Name,
                request.Description,
                request.Price,
                request.Size,
                request.IsAvailable
            );

            await repository.UpdateAsync(pizza);

            return new UpdatePizzaResponse(
                pizza.Id, 
                pizza.Name, 
                pizza.Description, 
                pizza.Price,
                pizza.Size,
                pizza.IsAvailable);
        }
    }
} 
