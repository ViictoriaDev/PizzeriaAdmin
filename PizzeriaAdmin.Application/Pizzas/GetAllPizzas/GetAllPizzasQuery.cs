using MediatR;
using PizzeriaAdmin.Application.Common.Results;

namespace PizzeriaAdmin.Application.Pizzas.GetAllPizzas
{
    public record GetAllPizzasQuery()
    : IRequest<Result<GetAllPizzasResponse>>; 
}
