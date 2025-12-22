using CRUDExample.Filters.ActionFilters;
using Entities;
using Microsoft.EntityFrameworkCore;
using Repositories;
using RepositoryContracts;
using Serilog;
using ServiceContracts.Contracts;
using Services;

namespace CRUDExample.StartupExtensions
{
    public static class ConfigureServicesExtension
    {
        public static void ConfigureServices(this WebApplicationBuilder builder)
        {
            // Logging configuration
            //builder.Logging.ClearProviders().AddConsole().AddDebug().AddEventLog().SetMinimumLevel(LogLevel.Debug);
            // Serilog
            builder.Host.UseSerilog((HostBuilderContext context, IServiceProvider services, LoggerConfiguration loggerConfiguration) =>
            {
                loggerConfiguration
                    .ReadFrom.Configuration(context.Configuration) // Read configuration settings from appsettings.json
                    .ReadFrom.Services(services); // Read services and make them available for serilog
            });
            builder.Services.AddTransient<ResponseHeaderActionFilter>();
            builder.Services.AddControllersWithViews(options =>
            {
                //options.Filters.Add<ResponseHeaderActionFilter>(5);
                var logger = builder.Services.BuildServiceProvider().GetService<ILogger<ResponseHeaderActionFilter>>();
                options.Filters.Add(new ResponseHeaderActionFilter(logger) { Key = "X-Custom-Key-Global", Value = "Custom-Value-Global", Order = 2 });
            });
            builder.Services.AddHttpLogging(options =>
            {
                options.LoggingFields = Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.RequestProperties | Microsoft.AspNetCore.HttpLogging.HttpLoggingFields.ResponsePropertiesAndHeaders;
            });
            // add services into IoC container
            builder.Services.AddScoped<ICountriesRepository, CountriesRepository>();
            builder.Services.AddScoped<IPersonsRepository, PersonsRepository>();
            builder.Services.AddScoped<ICountriesService, CountriesService>();
            builder.Services.AddScoped<IPersonsService, PersonsService>();
            builder.Services.AddTransient<PersonsListActionFilter>();
            if (builder.Environment.EnvironmentName != "Test")
            {
                builder.Services.AddDbContext<AppDbContext>(options =>
                {
                    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
                });
            }
        }
    }
}
