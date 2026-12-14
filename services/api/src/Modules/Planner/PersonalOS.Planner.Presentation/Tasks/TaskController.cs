using Microsoft.AspNetCore.Mvc;
using PersonalOS.Planner.Application.Tasks.CreateTask;
using PersonalOS.Planner.Application.Tasks.GetTask;
using PersonalOS.Planner.Application.Tasks.GetTasks;
using PersonalOS.Planner.Application.Tasks.Models;
using PersonalOS.Planner.Application.Tasks.UpdateTask;
using PersonalOS.Planner.Presentation.Tasks.Contracts;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace PersonalOS.Planner.Presentation.Tasks;

[ApiController]
[Route("api/v1/planner/tasks")]
public sealed class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(
        typeof(PlannerTaskDto), StatusCodes.Status201Created)]
    public async Task<ActionResult<PlannerTaskDto>> CreateAsync(
        [FromBody] CreateTaskRequest request,
        [FromServices] CreateTaskCommandHandler handler,
        [FromServices] GetTaskQueryHandler queryHandler,
        CancellationToken cancellationToken)
    {
        var command = new CreateTaskCommand(
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate);

        var id = await handler.HandleAsync(
            command, cancellationToken);

        var task = await queryHandler.HandleAsync(
            new GetTaskQuery(id), cancellationToken);

        return CreatedAtRoute(
            "GetPlannerTask",
            new { id },
            task);
    }

    [HttpGet("{id:guid}", Name = "GetPlannerTask")]
    [ProducesResponseType(
        typeof(PlannerTaskDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PlannerTaskDto>> GetAsync(
        Guid id,
        [FromServices] GetTaskQueryHandler handler,
        CancellationToken cancellationToken)
    {
        var task = await handler.HandleAsync(
            new GetTaskQuery(id),
            cancellationToken);

        if (task is null)
        {
            return NotFound();
        }

        return Ok(task);
    }

    [HttpGet]
    [ProducesResponseType(
        typeof(IReadOnlyList<PlannerTaskDto>),
        StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<PlannerTaskDto>>>
        GetAllAsync(
            [FromServices] GetTasksQueryHandler handler,
            CancellationToken cancellationToken,
            [FromQuery][Range(1, int.MaxValue)] int page = 1,
            [FromQuery][Range(1, 100)] int pageSize = 20)
    {

        if ((page - 1L) * pageSize > int.MaxValue)
        {
            ModelState.AddModelError(
                nameof(page),
                "The requested page offset is too large.");

            return ValidationProblem(ModelState);
        }

        var tasks = await handler.HandleAsync(
            new GetTasksQuery(page, pageSize),
            cancellationToken);

        return Ok(tasks);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(
        Guid id,
        [FromBody] UpdateTaskRequest request,
        [FromServices] UpdateTaskCommandHandler handler,
        CancellationToken cancellationToken)
    {
        var command = new UpdateTaskCommand(
            id,
            request.Title,
            request.Description,
            request.Priority,
            request.DueDate);

        var updated = await handler.HandleAsync(
            command, cancellationToken);

        if (!updated)
        {
            return NotFound();
        }

        return NoContent();
    }
}