using Microsoft.Extensions.DependencyInjection;
using FluentValidation;
using System;


namespace HMS.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var assembly = typeof(DependencyInjection).Assembly;

            // Finds every IRequestHandler<,> in this project
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));

            // Finds every AbstractValidator<T> in this project
            services.AddValidatorsFromAssembly(assembly);

            return services;
        }
    }
}
