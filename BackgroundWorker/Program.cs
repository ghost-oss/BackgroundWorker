using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Configuration;
using Sahil.Core.AWS.SQS.DependancyExtensions;
using System;
using Microsoft.Extensions.DependencyInjection;
using BackgroundWorker;

IHost host = Host.CreateDefaultBuilder(args)
    .ConfigureHostConfiguration(configurationBuilder =>
    {
        configurationBuilder.AddJsonFile($"appsettings.{Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")}.json", true, true);
    })
    .ConfigureServices((context, services) =>
    {
        services.ConfigureCoreAWSOptions(context.Configuration);
        services.ConfigureCoreSQS();

        services.AddHostedService<SQSBackgroundWorker>();

    })
    .Build();

host.Run();

