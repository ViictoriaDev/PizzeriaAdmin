using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;

namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public record CreatePizzaCommand(
        string Name,
        string Description,
        decimal Price,
        bool IsAvailable
    ) : IRequest<CreatePizzaResponse>;
}
