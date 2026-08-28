using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.DeletePizza
{
    public record DeletePizzaCommand(Guid Id
    ) : IRequest<Result<DeletePizzaResponse>>;
}
