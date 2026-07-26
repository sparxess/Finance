using Finance.CurrencyService.Application;
using Microsoft.Extensions.Logging;
using Quartz;
using Quartz.Logging;

namespace Finance.CurrencyService.Worker.Jobs;

[DisallowConcurrentExecution]
public class CbrCurrancyRatesSyncJob(
    CurrencyRatesSyncService syncService,
    ILogger<CbrCurrancyRatesSyncJob> logger) : IJob
{
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            logger.LogInformation("Запущена синхронизация курсов валют с ЦБ РФ.");
            await syncService.SyncAsync(context.CancellationToken);
            logger.LogInformation("Синхронизация курсов валют с ЦБ РФ успешно завершена.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Ошибка при синхронизации курсов валют с ЦБ РФ.");
        }
    }
}
