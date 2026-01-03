using System.Net.Mail;

namespace MinimalCQRS.Sample.Api.Validation;

public sealed class RfcEmailValidator : IEmailValidator
{
    public bool IsValid(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return false;

        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch
        {
            return false;
        }
    }
}