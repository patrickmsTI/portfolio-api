using PortfolioAPI.Application.Common.Models;

namespace PortfolioAPI.Application.Common.Interfaces;

public interface IEmailService
{
    Task SendContactAsync(ContactEmailRequest request, CancellationToken cancellationToken);
}
