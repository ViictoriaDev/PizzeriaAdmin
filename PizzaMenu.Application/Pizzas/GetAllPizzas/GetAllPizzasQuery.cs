using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMenu.Application.Pizzas.GetAllPizzas
{
    public record GetAllPizzasQuery()
    : IRequest<GetAllPizzasResponse>; 
}
