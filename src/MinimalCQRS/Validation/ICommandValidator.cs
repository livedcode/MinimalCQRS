
namespace MinimalCQRS.Validation;
/// <summary>
/// Validates a command before it is handled.
/// Throw an exception if validation fails.
/// </summary>
public interface ICommandValidator<in TCommand>
{
    IEnumerable<string> Validate(TCommand command);
}