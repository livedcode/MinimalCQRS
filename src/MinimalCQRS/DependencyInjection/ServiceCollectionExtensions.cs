using Microsoft.Extensions.DependencyInjection;
using MinimalCQRS.Commands;
using MinimalCQRS.Execution;
using MinimalCQRS.Queries;
using MinimalCQRS.Validation;
using System.Reflection;


namespace MinimalCQRS.DependencyInjection;
/// <summary>
/// Dependency injection helpers for MinimalCQRS.
/// </summary>
public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddMinimalCqrs(
     this IServiceCollection services,
     params Assembly[] assemblies)
    {
        // ✅ MUST be scoped
        services.AddScoped<IDispatcher, Dispatcher>();

        foreach (var assembly in assemblies)
        {
            RegisterOpenGenerics(
                services,
                assembly,
                typeof(ICommandHandler<>),
                ServiceLifetime.Scoped);

            RegisterOpenGenerics(
                services,
                assembly,
                typeof(ICommandHandler<,>),
                ServiceLifetime.Scoped);

            RegisterOpenGenerics(
                services,
                assembly,
                typeof(IQueryHandler<,>),
                ServiceLifetime.Scoped);

            RegisterOpenGenerics(
                services,
                assembly,
                typeof(ICommandValidator<>),
                ServiceLifetime.Scoped);
        }

        return services;
    }


    // 🔒 MUST be inside the class
    private static void RegisterOpenGenerics(
        IServiceCollection services,
        Assembly assembly,
        Type openGeneric,
        ServiceLifetime lifetime)
    {
        var implementations = assembly
            .GetTypes()
            .Where(t =>
                !t.IsAbstract &&
                !t.IsInterface &&
                t.GetInterfaces().Any(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == openGeneric));

        foreach (var implementation in implementations)
        {
            foreach (var service in implementation.GetInterfaces()
                .Where(i =>
                    i.IsGenericType &&
                    i.GetGenericTypeDefinition() == openGeneric))
            {
                services.Add(new ServiceDescriptor(service, implementation, lifetime));
            }
        }
    }
}