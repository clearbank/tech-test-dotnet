using ClearBank.DeveloperTest.Repositories;
using ClearBank.DeveloperTest.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ClearBank.DeveloperTest.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddClearBankDeveloperTest(this IServiceCollection services)
    {
        services.AddScoped<IAccountRepositoryFactory, AccountRepositoryFactory>();
        services.AddScoped<IPaymentService, PaymentService>();

        return services;
    }
}
