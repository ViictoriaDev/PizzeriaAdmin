using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using MediatR;
using PizzeriaAdmin.Application.Common.Results;

namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public record CreatePizzaCommand(
        string Name,
        string Description,
        decimal Price,
        bool IsAvailable
    ) : IRequest<Result<CreatePizzaResponse>>;
}
