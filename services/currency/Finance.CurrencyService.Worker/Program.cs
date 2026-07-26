using Finance.CurrencyService.Application;
using Finance.CurrencyService.Infrastructure.Cbr;
using Finance.CurrencyService.Infrastructure.Persistence;
using Finance.CurrencyService.Worker.Jobs;
using Finance.CurrencyService.Worker.Options;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Quartz;
using System.Text;

Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);

var builder = Host.CreateApplicationBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("Finance")
    ?? throw new InvalidOperationException("Строка подключения 'Finance' не настроена.");

var cbrOptions = builder.Configuration
    .GetSection(CbrOptions.SectionName)
    .Get<CbrOptions>() ?? new CbrOptions();

builder.Services.AddDbContext<CurrencyDbContext>(options => options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddHttpClient<ICbrCurrancyRatesClient, CbrCurrancyRatesClient>(client =>
{
    client.BaseAddress = new Uri(cbrOptions.Url);
});

builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddScoped<CurrencyRatesSyncService>();

builder.Services.AddQuartz(q =>
{
    q.AddJob<CbrCurrancyRatesSyncJob>(configurator => configurator.WithIdentity(nameof(CbrCurrancyRatesSyncJob)));
    q.AddTrigger(configurator => configurator
        .ForJob(nameof(CbrCurrancyRatesSyncJob))
        .WithIdentity($"{nameof(CbrCurrancyRatesSyncJob)}-trigger")
        .WithCronSchedule(cbrOptions.Cron, builder => builder.WithMisfireHandlingInstructionIgnoreMisfires()));
});

builder.Services.AddQuartzHostedService(options => options.WaitForJobsToComplete = true);

var host = builder.Build();
host.Run();
