namespace SmartBook.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendVerificationEmailAsync(string toEmail, string nombre, string verificationLink);
        Task SendConfirmationEmailAsync(string toEmail, string nombre);
        Task SendPasswordResetEmailAsync(string toEmail, string nombre, string resetLink);
        Task SendAsync(string to, string subject, string body);
    }
}
