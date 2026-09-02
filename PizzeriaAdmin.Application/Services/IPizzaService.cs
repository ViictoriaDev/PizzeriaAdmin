using PizzeriaAdmin.Application.Common.Results;

namespace PizzeriaAdmin.Application.Services
{
    public interface IPizzaService
    {
        Task<Result> EnsurePizzaNameIsUniqueAsync(string name, Guid? pizzaIdToIgnore = null);
    }
}
