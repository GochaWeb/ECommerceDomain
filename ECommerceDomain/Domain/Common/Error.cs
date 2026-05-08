namespace ECommerceDomain.Domain.Common;

public sealed record Error(string code, string Message)
{
    public static readonly Error None = new(string.Empty, string.Empty);

    public static Error NotFound(string message)
    {
        return new Error("NotFound", message);
    }

    public static Error Validation(string message)
    {
        return new Error("Validations", message);
    }

    public static Error Conflict(string message)
    {
        return new Error("Conflict", message);
    }
}
