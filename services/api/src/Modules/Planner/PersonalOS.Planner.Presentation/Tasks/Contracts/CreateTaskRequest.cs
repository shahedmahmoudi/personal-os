using System.ComponentModel.DataAnnotations;
using PersonalOS.Planner.Domain.Tasks;

namespace PersonalOS.Planner.Presentation.Tasks.Contracts;

public sealed record CreateTaskRequest(
    [Required]
    [StringLength(PlannerTask.MaxTitleLength)]
    string Title,

    [StringLength(PlannerTask.MaxDescriptionLength)]
    string? Description = null,

    [EnumDataType(typeof(PlannerTaskPriority))]
    PlannerTaskPriority Priority = PlannerTaskPriority.Normal,

    DateOnly? DueDate = null);