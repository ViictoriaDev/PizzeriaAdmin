using System;
using System.Collections.Generic;
using System.Text;

namespace PizzaMenu.Application.Services
{
    public interface IPizzaService
    {
        Task EnsurePizzaNameIsUniqueAsync(string name, Guid? ignoredPizzaId = null);
    }
}
