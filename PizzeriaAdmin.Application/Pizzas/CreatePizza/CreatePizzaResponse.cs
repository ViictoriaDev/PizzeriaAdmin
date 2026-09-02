using PizzeriaAdmin.Domain.Enums;

namespace PizzeriaAdmin.Application.Pizzas.CreatePizza
{
    public record CreatePizzaResponse(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        bool IsAvailable,
        EPizzaSize Size,
        DateTime CreatedAt
    );
}