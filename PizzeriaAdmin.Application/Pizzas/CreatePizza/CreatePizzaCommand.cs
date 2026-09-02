using MediatR;
using PizzeriaAdmin.Application.Common.Results;
using PizzeriaAdmin.Domain.Enums;

namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public record CreatePizzaCommand(
        string Name,
        string Description,
        decimal Price,
        EPizzaSize Size,
        bool IsAvailable
    ) : IRequest<Result<CreatePizzaResponse>>;
}
