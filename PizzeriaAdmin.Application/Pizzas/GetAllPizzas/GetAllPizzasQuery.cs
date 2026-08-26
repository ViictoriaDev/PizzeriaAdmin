using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.GetAllPizzas
{
    public record GetAllPizzasQuery()
    : IRequest<GetAllPizzasResponse>; 
}
