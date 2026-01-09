namespace PortfolioAPI.Infrastructure.Services;

public sealed class EmailOptions
{
    public string? Host { get; init; }
    public int Port { get; init; } = 587;
    public string? UserName { get; init; }
    public string? Password { get; init; }
    public bool EnableSsl { get; init; } = true;
    public string? FromName { get; init; }
    public string? FromEmail { get; init; }
    public string? ToEmail { get; init; }
}
