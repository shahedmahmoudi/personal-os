namespace PersonalOS.Planner.Domain.Exceptions;

public sealed class PlannerTaskStateException
    : InvalidOperationException
{
    public PlannerTaskStateException()
    {
    }

    public PlannerTaskStateException(string message)
        : base(message)
    {
    }

    public PlannerTaskStateException(
        string message,
        Exception innerException)
        : base(message, innerException)
    {
    }
}