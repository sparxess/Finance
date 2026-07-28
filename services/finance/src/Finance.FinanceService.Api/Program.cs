using Finance.FinanceService.Application.Favorites.Queries;
using Finance.FinanceService.Domain.Currencies;
using Finance.FinanceService.Domain.Favorite;
using Finance.FinanceService.Infrastructure.Persistence;
using Finance.Shared.Handlers;
using Finance.Shared.Jwt;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("Finance")
    ?? throw new InvalidOperationException("Строка подключения 'Finance' не настроена.");

builder.Services.AddDbContext<FinanceDbContext>(options => options
    .UseNpgsql(connectionString)
    .UseSnakeCaseNamingConvention());

builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(GetFavoritesByUserQuery).Assembly));

builder.Services.AddScoped<ICurrencyRepository, CurrencyRepository>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();

builder.Services.AddFinanceJwtAuthentication(builder.Configuration);
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();