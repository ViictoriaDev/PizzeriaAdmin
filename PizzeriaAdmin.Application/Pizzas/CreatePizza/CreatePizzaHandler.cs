using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Application.Services;
using PizzeriaAdmin.Domain.Pizzas;
using PizzeriaAdmin.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public class CreatePizzaHandler(
        IPizzaRepository repository,
        IPizzaService service
    ) : IRequestHandler<CreatePizzaCommand, Result<CreatePizzaResponse>>
    {
        public async Task<Result<CreatePizzaResponse>> Handle(CreatePizzaCommand request, CancellationToken ct)
        {
            var nameValidation = await service.EnsurePizzaNameIsUniqueAsync(request.Name);

            if (nameValidation.IsFailure)
                return nameValidation.Error!;

            var pizza = new Pizza(
                request.Name,
                request.Description,
                request.Price,
                request.IsAvailable,
                request.Size
            );

            await repository.AddAsync(pizza);

            return new CreatePizzaResponse(
                pizza.Id,
                pizza.Name,
                pizza.Description,
                pizza.Price,
                pizza.IsAvailable,
                pizza.Size,
                pizza.CreatedAt
            );
        }
    }
}
