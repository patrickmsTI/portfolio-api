using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Options;
using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Common.Models;

namespace PortfolioAPI.Infrastructure.Services;

public sealed class SmtpEmailService : IEmailService
{
    private readonly EmailOptions _options;

    public SmtpEmailService(IOptions<EmailOptions> options)
    {
        _options = options.Value;
    }

    public async Task SendContactAsync(ContactEmailRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.Host) ||
            string.IsNullOrWhiteSpace(_options.FromEmail) ||
            string.IsNullOrWhiteSpace(_options.ToEmail))
        {
            throw new InvalidOperationException("Email settings are not configured.");
        }

        using var message = new MailMessage
        {
            From = new MailAddress(_options.FromEmail, _options.FromName),
            Subject = request.Subject,
            Body = BuildBody(request),
            IsBodyHtml = false
        };

        message.To.Add(_options.ToEmail);
        message.ReplyToList.Add(new MailAddress(request.Email, request.Name));

        using var client = new SmtpClient(_options.Host, _options.Port)
        {
            EnableSsl = _options.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(_options.UserName))
        {
            client.Credentials = new NetworkCredential(_options.UserName, _options.Password);
        }

        await client.SendMailAsync(message);
    }

    private static string BuildBody(ContactEmailRequest request)
    {
        return $"Name: {request.Name}\n" +
               $"Email: {request.Email}\n" +
               $"Subject: {request.Subject}\n\n" +
               "Message:\n" +
               request.Message;
    }
}
