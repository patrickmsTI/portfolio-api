using Amazon.DynamoDBv2;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using PortfolioAPI.Application.Common.Interfaces;
using PortfolioAPI.Domain.Constants;
using PortfolioAPI.Infrastructure.Data;
using PortfolioAPI.Infrastructure.Data.Interceptors;
using PortfolioAPI.Infrastructure.Identity;
using PortfolioAPI.Infrastructure.Persistence.Repositories;
using PortfolioAPI.Infrastructure.Services;

namespace Microsoft.Extensions.DependencyInjection;

public static class DependencyInjection
{
    public static void AddInfrastructureServices(this IHostApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("PortfolioAPIDb");
        Guard.Against.Null(connectionString, message: "Connection string 'PortfolioAPIDb' not found.");

        builder.Services.AddScoped<ISaveChangesInterceptor, AuditableEntityInterceptor>();
        builder.Services.AddScoped<ISaveChangesInterceptor, DispatchDomainEventsInterceptor>();

        builder.Services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.AddInterceptors(sp.GetServices<ISaveChangesInterceptor>());
            options.UseSqlServer(connectionString);
            options.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        });


        builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        builder.Services.AddScoped<ApplicationDbContextInitialiser>();

        builder.Services.AddScoped<IPhotoRepository, PhotoRepository>();
        builder.Services.AddScoped<IConfigRepository, ConfigRepositoryDynamo>();


        builder.Services.AddAWSService<Amazon.S3.IAmazonS3>();
        builder.Services.AddAWSService<IAmazonDynamoDB>();

        builder.Services.AddScoped<IPhotoRepository, PhotoRepositoryDynamo>();
        builder.Services.AddScoped<IVideoRepository, VideoRepositoryDynamo>();
        builder.Services.AddScoped<IAwsS3Service, AwsS3Service>();
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection("Email"));
        builder.Services.AddScoped<IEmailService, SmtpEmailService>();

        builder.Services.AddAuthentication()
            .AddBearerToken(IdentityConstants.BearerScheme);

        builder.Services.AddAuthorizationBuilder();

        builder.Services
            .AddIdentityCore<ApplicationUser>()
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddApiEndpoints();

        builder.Services.AddSingleton(TimeProvider.System);
        builder.Services.AddTransient<IIdentityService, IdentityService>();

        builder.Services.AddAuthorization(options =>
            options.AddPolicy(Policies.CanPurge, policy => policy.RequireRole(Roles.Administrator)));
    }
}
