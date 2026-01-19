using AutoMapper;
using BankingApp.Application.Interfaces.Repositories;
using BankingApp.Application.Interfaces.Services;
using BankingApp.Application.Mappings;
using BankingApp.Infrastructure.Repositories;
using BankingApp.Infrastructure.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingApp.Presentation
{
    public class Configuration
    {
        public IServiceProvider ServiceProvider { get; }

        public Configuration()
        {
            var services = new ServiceCollection();

            var mapperConfig = new MapperConfiguration(cfg =>
            {
                cfg.AddProfile<MappingProfile>();
            }, NullLoggerFactory.Instance);
            var mapper = mapperConfig.CreateMapper();
            services.AddSingleton(mapper);

            services.AddSingleton<IAccountRepository, AccountRepository>();
            services.AddSingleton<ICustomerRepository, CustomerRepository>();
            services.AddSingleton<IAccountNumberGenerator, AccountNumberGenerator>();

            services.AddScoped<IAccountService, AccountService>();

            services.AddScoped<BankApplication>();

            ServiceProvider = services.BuildServiceProvider();
        }

        #region public methods

        /// <summary>
        /// Gets a services
        /// </summary>
        public T GetService<T>() where T : notnull
        {
            return ServiceProvider.GetRequiredService<T>();
        }

        /// <summary>
        /// Disposes service provider and all registered services.
        /// </summary>
        public void Dispose()
        {
            if (ServiceProvider is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        #endregion
    }
}
