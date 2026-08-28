using MediatR;
using PizzeriaAdmin.Application.Common.Results;

namespace PizzeriaAdmin.Application.Pizzas.UpdatePizza
{
    public record UpdatePizzaCommand(Guid Id, string Name, string Description, decimal Price, bool IsAvailable
    ) : IRequest<Result<UpdatePizzaResponse>>;
}
