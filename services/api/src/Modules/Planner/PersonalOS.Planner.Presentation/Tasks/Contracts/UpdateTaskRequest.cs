using System.ComponentModel.DataAnnotations;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Presentation.Tasks.Contracts;

public sealed record UpdateTaskRequest(
    [Required]
    [StringLength(PlannerTask.MaxTitleLength)]
    string Title,

    [StringLength(PlannerTask.MaxDescriptionLength)]
    string? Description,

    [EnumDataType(typeof(PlannerTaskPriority))]
    PlannerTaskPriority Priority,

    DateOnly? DueDate);