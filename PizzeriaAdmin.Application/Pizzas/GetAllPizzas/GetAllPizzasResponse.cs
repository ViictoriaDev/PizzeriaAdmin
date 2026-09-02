using PizzeriaAdmin.Domain.Enums;

namespace PizzeriaAdmin.Application.Pizzas.GetAllPizzas
{
    public record PizzaDto(
        Guid Id,
        string Name,
        string Description,
        decimal Price,
        EPizzaSize Size,
        bool IsAvailable);
    public record GetAllPizzasResponse(IEnumerable<PizzaDto> Pizzas);
}