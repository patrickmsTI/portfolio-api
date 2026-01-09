using System.Net.Mail;
using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Application.Common.Models;

namespace PortfolioAPI.Web.Endpoints;

public static class Email
{
    public static IEndpointRouteBuilder MapEmailEndpoints(this IEndpointRouteBuilder app)
    {
        var email = app.MapGroup("/email")
            .WithTags("Email");

        email.MapPost("/send", async (ContactEmailRequest request, IEmailService emailService, CancellationToken cancellationToken) =>
        {
            var errors = Validate(request);
            if (errors.Count > 0)
            {
                return Results.ValidationProblem(errors);
            }

            await emailService.SendContactAsync(request, cancellationToken);
            return Results.Ok(new { status = "sent" });
        })
        .Accepts<ContactEmailRequest>("application/json")
        .Produces(StatusCodes.Status200OK)
        .Produces(StatusCodes.Status400BadRequest)
        .WithName("SendContactEmail")
        .WithSummary("Sends a contact email")
        .WithDescription("Sends a contact form submission to the configured recipient.");

        return app;
    }

    private static Dictionary<string, string[]> Validate(ContactEmailRequest request)
    {
        var errors = new Dictionary<string, string[]>();

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            errors["name"] = ["Name is required."];
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            errors["email"] = ["Email is required."];
        }
        else if (!IsValidEmail(request.Email))
        {
            errors["email"] = ["Email is invalid."];
        }

        if (string.IsNullOrWhiteSpace(request.Subject))
        {
            errors["subject"] = ["Subject is required."];
        }

        if (string.IsNullOrWhiteSpace(request.Message))
        {
            errors["message"] = ["Message is required."];
        }

        return errors;
    }

    private static bool IsValidEmail(string email)
    {
        try
        {
            _ = new MailAddress(email);
            return true;
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
