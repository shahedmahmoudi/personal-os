using Microsoft.AspNetCore.Mvc;
using PersonalOS.Planner.Application.Tasks.CreateTask;
using PersonalOS.Planner.Application.Tasks.GetTask;
using PersonalOS.Planner.Application.Tasks.GetTasks;
using PersonalOS.Planner.Application.Tasks.Models;
using PersonalOS.Planner.Application.Tasks.UpdateTask;
using PersonalOS.Planner.Presentation.Tasks.Contracts;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;
using PersonalOS.Planner.Application.Tasks.StartTask;
using PersonalOS.Planner.Application.Tasks.CompleteTask;
using PersonalOS.Planner.Application.Tasks.CancelTask;

namespace PersonalOS.Planner.Presentation.Tasks;

[ApiController]
[Route("api/v1/planner/tasks")]
[ProducesResponseType(
    typeof(ProblemDetails),
    StatusCodes.Status500InternalServerError)]
public sealed class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(
        typeof(PlannerTaskDto), StatusCodes.Status201Created)]
    [ProducesResponseType(
    typeof(ValidationProblemDetails),
    StatusCodes.Status400BadRequest)]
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
        typeof(PlannerTaskDto),
        StatusCodes.Status200OK)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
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
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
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
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ValidationProblemDetails),
        StatusCodes.Status400BadRequest)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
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

    [HttpPost("{id:guid}/start")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> StartAsync(
        Guid id,
        [FromServices] StartTaskCommandHandler handler,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(handler);

        var result = await handler.HandleAsync(
            new StartTaskCommand(id),
            cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/complete")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CompleteAsync(
            Guid id,
            [FromServices] CompleteTaskCommandHandler handler,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(handler);

        var result = await handler.HandleAsync(
            new CompleteTaskCommand(id),
            cancellationToken);

        return result ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(
        StatusCodes.Status204NoContent)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status404NotFound)]
    [ProducesResponseType(
        typeof(ProblemDetails),
        StatusCodes.Status409Conflict)]
    public async Task<IActionResult> CancelAsync(
            Guid id,
            [FromServices] CancelTaskCommandHandler handler,
            CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(handler);

        var result = await handler.HandleAsync(
            new CancelTaskCommand(id),
            cancellationToken);

        return result ? NoContent() : NotFound();
    }
}