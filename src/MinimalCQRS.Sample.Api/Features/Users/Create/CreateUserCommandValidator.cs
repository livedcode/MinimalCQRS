using MinimalCQRS.Sample.Api.Validation;
using MinimalCQRS.Validation;
using System;
using System.Net.Mail;
namespace MinimalCQRS.Sample.Api.Features.Users.Create;

public sealed class CreateUserCommandValidator
    : ICommandValidator<CreateUserCommand>
{
    private readonly IEmailValidator _emailValidator;

    public CreateUserCommandValidator(IEmailValidator emailValidator)
    {
        _emailValidator = emailValidator;
    }

    public IEnumerable<string> Validate(CreateUserCommand command)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(command.Email))
            errors.Add("Email is required.");

        if (command.Email?.Length > 256)
            errors.Add("Email is too long.");

        if (!string.IsNullOrWhiteSpace(command.Email) &&
            !_emailValidator.IsValid(command.Email))
        {
            errors.Add("Email format is invalid.");
        }

        return errors;
    }
}