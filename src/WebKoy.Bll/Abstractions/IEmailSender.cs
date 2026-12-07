namespace WebKoy.Bll.Abstractions;

public interface IEmailSender
{
    Task SendEmailAsync(string email, string subject, string htmlMessage);
}
