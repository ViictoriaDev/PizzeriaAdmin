using MediatR;
using Microsoft.AspNetCore.Mvc;
using PizzeriaAdmin.Application.Pizzas.CreatePizza;
using PizzeriaAdmin.Application.Pizzas.DeletePizza;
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
        var result = await mediator.Send(new GetAllPizzasQuery(), ct);

        if (result.IsFailure)
            return BadRequest(result.Error);

        return Ok(result.Value);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<GetPizzaByIdResponse>> GetById(Guid id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetPizzaByIdQuery(id), ct);

        if (result.IsFailure)
            return NotFound(result.Error);

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<ActionResult<CreatePizzaResponse>> Create(CreatePizzaRequest request, CancellationToken ct)
    {
        var command = new CreatePizzaCommand(
            request.Name,
            request.Description,
            request.Price,
            request.Size,
            request.IsAvailable
        );

        var result = await mediator.Send(command, ct);

        if (result.IsFailure)
            return Conflict(result.Error);

        return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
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
            request.Size,
            request.IsAvailable
        );

        var result = await mediator.Send(command, ct);

        if (result.IsFailure)
        {
            if (result.Error!.Code == "Pizza.NotFound")
                return NotFound(result.Error);

            if (result.Error.Code == "Pizza.DuplicateName")
                return Conflict(result.Error);

            return BadRequest(result.Error);
        }

        return Ok(result.Value);
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult<DeletePizzaResponse>> Delete(Guid id, CancellationToken ct)
    {
        var command = new DeletePizzaCommand(id);

        var result = await mediator.Send(command, ct);

        if (result.IsFailure)
            return NotFound(result.Error);

        return Ok(result.Value);
    }
}

