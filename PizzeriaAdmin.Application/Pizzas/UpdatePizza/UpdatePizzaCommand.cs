using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Domain.Enums;

namespace PizzeriaAdmin.Application.Pizzas.UpdatePizza
{
    public record UpdatePizzaCommand(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        EPizzaSize Size,
        bool IsAvailable
    ) : IRequest<Result<UpdatePizzaResponse>>;
}
