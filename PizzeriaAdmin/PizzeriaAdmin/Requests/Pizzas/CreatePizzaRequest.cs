using PizzeriaAdmin.Domain.Enums;

namespace PizzeriaAdmin.Requests.Pizzas
{
    public record CreatePizzaRequest(
        string Name,
        string Description,
        decimal Price,
        EPizzaSize Size,
        bool IsAvailable);
}
