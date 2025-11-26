using Microsoft.Extensions.Logging;
using SmartBook.Application.Interfaces.Services;
using SmartBook.Application.Utils;
using System.Net;
using System.Net.Mail;

namespace SmartBook.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly SmtpOptions _smtp;
        private readonly ILogger<EmailService> _logger;

        public EmailService(ILogger<EmailService> logger)
        {
            _logger = logger;

            // Configuración fija (sin IConfiguration)
            _smtp = new SmtpOptions
            {
                Host = "smtp.gmail.com",
                Port = 587,
                User = "tetesteven37@gmail.com",
                Pass = "wqyj tbdx ccwm nzvr ", // Debe ser contraseña de aplicación
                FromName = "SmartBook"
            };
        }

        public async Task SendAsync(string to, string subject, string body)
        {
            try
            {
                ValidateEmailParameters(to, subject, body);

                using var client = new SmtpClient(_smtp.Host)
                {
                    Port = _smtp.Port,
                    Credentials = new NetworkCredential(_smtp.User, _smtp.Pass),
                    EnableSsl = true
                };

                using var mail = new MailMessage
                {
                    From = new MailAddress(_smtp.User, _smtp.FromName),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = false
                };

                mail.To.Add(to);

                await client.SendMailAsync(mail);
                _logger.LogInformation("Email enviado a {Email}", to);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enviando email a {Email}", to);
                throw;
            }
        }

        public Task SendVerificationEmailAsync(string email, string nombre, string link)
        {
            string subject = "Verifica tu cuenta - SmartBook";
            string body = $@"
Hola {nombre},

Para activar tu cuenta, ingresa al siguiente enlace:
{link}

Este enlace expirará en 48 horas.

Saludos,
SmartBook";

            return SendAsync(email, subject, body);
        }

        public Task SendConfirmationEmailAsync(string email, string nombre)
        {
            string subject = "Cuenta verificada - SmartBook";
            string body = $@"
Hola {nombre},

Tu cuenta ha sido verificada exitosamente.

Gracias por registrarte.

SmartBook";

            return SendAsync(email, subject, body);
        }

        public Task SendPasswordResetEmailAsync(string email, string nombre, string resetLink)
        {
            string subject = "Restablecimiento de contraseña - SmartBook";
            string body = $@"
Hola {nombre},

Para restablecer tu contraseña:
{resetLink}

SmartBook";

            return SendAsync(email, subject, body);
        }

        private static void ValidateEmailParameters(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to))
                throw new ArgumentException("El destinatario no puede estar vacío");

            if (string.IsNullOrWhiteSpace(subject))
                throw new ArgumentException("El asunto no puede estar vacío");

            new MailAddress(to); 
        }
    }
}
