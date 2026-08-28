using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Pizzas.GetPizzaById
{
    public record GetPizzaByIdQuery(Guid Id
    ) : IRequest<Result<GetPizzaByIdResponse>>;
}
