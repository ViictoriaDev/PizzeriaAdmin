using MediatR;
using PizzeriaAdmin.Domain.Pizzas;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.GetPizzaById
{
    public class GetPizzaByIdHandler(IPizzaRepository repository)
        : IRequestHandler<GetPizzaByIdQuery, GetPizzaByIdResponse>
    {
        public async Task<GetPizzaByIdResponse> Handle(GetPizzaByIdQuery request, CancellationToken ct)
        {
            var pizza = await repository.GetByIdAsync(request.Id)
                ?? throw new KeyNotFoundException("Pizza não encontrada.");

            return new GetPizzaByIdResponse(pizza.Id, pizza.Name, pizza.Description, pizza.Price, pizza.IsAvailable);
        }
    }
}
