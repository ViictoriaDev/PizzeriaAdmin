using PizzeriaAdmin.Application.Common.Results;
using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Services
{
    public interface IPizzaService
    {
        Task<Result> EnsurePizzaNameIsUniqueAsync(string name, Guid? pizzaIdToIgnore = null);
    }
}
