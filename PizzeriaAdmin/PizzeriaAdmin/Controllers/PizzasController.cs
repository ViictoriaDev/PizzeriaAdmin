using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzeriaAdmin.Application.Pizzas.CreatePizza;
using PizzeriaAdmin.Application.Pizzas.GetAllPizzas;
using PizzeriaAdmin.Application.Pizzas.GetPizzaById;
using PizzeriaAdmin.Application.Pizzas.UpdatePizza;
using PizzeriaAdmin.Requests.Pizzas;

namespace PizzeriaAdmin.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PizzasController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<GetAllPizzasResponse>> GetAll(CancellationToken ct)
    {
        var response = await mediator.Send(new GetAllPizzasQuery(), ct);

        return Ok(response);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetPizzaByIdResponse>> GetById(Guid id, CancellationToken ct)
    {
        var response = await mediator.Send(new GetPizzaByIdQuery(id), ct);

        return Ok(response);
    }

    [HttpGet("{name:}")]

    [HttpPost]
    public async Task<ActionResult<CreatePizzaResponse>> Create(CreatePizzaRequest request, CancellationToken ct)
    {
        var command = new CreatePizzaCommand(
            request.Name,
            request.Description,
            request.Price,
            request.IsAvailable
        );

        var response = await mediator.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id = response.Id }, response);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<UpdatePizzaResponse>> Update(
        Guid id,
        UpdatePizzaRequest request,
        CancellationToken ct)
    {
        var command = new UpdatePizzaCommand(
            id,
            request.Name,
            request.Description,
            request.Price,
            request.IsAvailable
        );

        var response = await mediator.Send(command, ct);

        return Ok(response);

        //endpoint delete pendente
    }
}

