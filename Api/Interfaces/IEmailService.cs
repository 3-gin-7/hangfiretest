namespace Api.Interfaces;

public interface IEmailService
{
    Task SendEmail(string email, string message);
}