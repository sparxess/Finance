using Finance.DbMigrator;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build();

var connectionString = configuration.GetConnectionString("Finance")
    ?? throw new InvalidOperationException("Строка подключения 'Finance' не настроена.");

var optionsBuilder = new DbContextOptionsBuilder<MigrationDbContext>()
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention();

using var context = new MigrationDbContext(optionsBuilder.Options);

try
{
    Console.WriteLine("Применение миграций базы данных...");

    var pendingMigrations = await context.Database.GetPendingMigrationsAsync();
    var pendingList = pendingMigrations.ToList();

    if (pendingList.Count == 0)
    {
        Console.WriteLine("База данных уже актуальна. Миграции не требуются.");
        return 0;
    }

    await context.Database.MigrateAsync();
    Console.WriteLine("Миграции успешно применены.");
    return 0;
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Ошибка применения миграций: {ex.Message}");
    return 1;
}