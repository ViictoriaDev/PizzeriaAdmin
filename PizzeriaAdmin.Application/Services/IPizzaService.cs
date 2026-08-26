using System;
using System.Collections.Generic;
using System.Text;

namespace PizzeriaAdmin.Application.Services
{
    public interface IPizzaService
    {
        Task EnsurePizzaNameIsUniqueAsync(string name, Guid? ignoredPizzaId = null);
    }
}
