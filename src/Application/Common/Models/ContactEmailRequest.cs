namespace PortfolioAPI.Application.Common.Models;

public sealed record ContactEmailRequest(string Name, string Email, string Subject, string Message);
