using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMenu.Application.Pizzas.GetPizzaById
{
    public record GetPizzaByIdQuery(Guid Id
    ) : IRequest<GetPizzaByIdResponse>;
}
