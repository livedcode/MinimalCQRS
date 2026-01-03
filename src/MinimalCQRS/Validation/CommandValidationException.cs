
namespace MinimalCQRS.Validation;
public sealed class CommandValidationException : Exception
{
    public IReadOnlyList<string> Errors { get; }

    public CommandValidationException(IEnumerable<string> errors)
        : base("Command validation failed")
    {
        Errors = errors.ToList();
    }
}