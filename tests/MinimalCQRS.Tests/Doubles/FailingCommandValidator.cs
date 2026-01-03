using MinimalCQRS.Validation;

namespace MinimalCQRS.Tests.Doubles;

public sealed class FailingCommandValidator : ICommandValidator<FailingCommand>
{
    public IEnumerable<string> Validate(FailingCommand command)
    {
        if (command.Value < 0)
            yield return "Value must be >= 0.";
    }
}
