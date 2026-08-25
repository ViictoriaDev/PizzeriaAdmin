using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMenu.Application.Pizzas.GetPizzaById
{
    public record GetPizzaByIdResponse(Guid Id, string Name, string Description, decimal Price, bool IsAvailable);
}
