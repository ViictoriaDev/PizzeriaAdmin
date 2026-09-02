using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Domain.Pizzas;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.GetPizzaById
{
    public class GetPizzaByIdHandler(IPizzaRepository repository)
        : IRequestHandler<GetPizzaByIdQuery, Result<GetPizzaByIdResponse>>
    {
        public async Task<Result<GetPizzaByIdResponse>> Handle(GetPizzaByIdQuery request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id);

            if (pizza is null)
                return PizzaErrors.NotFound(request.Id);

            return new GetPizzaByIdResponse(
                pizza.Id,
                pizza.Name, 
                pizza.Description,
                pizza.Price,
                pizza.Size,
                pizza.IsAvailable);
        }
    }
}
