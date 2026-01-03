using MinimalCQRS.Tests.Doubles;
using MinimalCQRS.Validation;


namespace MinimalCQRS.Tests.Validators;
public sealed class SecondFailingCommandValidator
    : ICommandValidator<FailingCommand>
{
    public IEnumerable<string> Validate(FailingCommand command)
    {
        yield return "Second validator fired.";
    }
}