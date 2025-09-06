using Api.Interfaces;

namespace Api.Services;

public class EmailService : IEmailService
{
    public Task SendEmail(string email, string message)
    {
        Console.WriteLine($"Sending email to {email} with message: {message}");
        return Task.CompletedTask;
    }
}