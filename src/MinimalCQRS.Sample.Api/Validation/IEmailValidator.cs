namespace MinimalCQRS.Sample.Api.Validation;

public interface IEmailValidator
{
    bool IsValid(string email);
}