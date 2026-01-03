using MinimalCQRS.Validation;

namespace MinimalCQRS.Tests.Doubles;

public sealed class FailingCommandSecondValidator : ICommandValidator<FailingCommand>
{
    public IEnumerable<string> Validate(FailingCommand command)
    {
        if (command.Value == 13)
            yield return "Value 13 is not allowed.";
    }
}
