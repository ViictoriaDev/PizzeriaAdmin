using MediatR;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.UpdatePizza
{
    public record UpdatePizzaCommand(Guid Id, string Name, string Description, decimal Price, bool IsAvailable
    ) : IRequest<UpdatePizzaResponse>;
}
