namespace Finance.FinanceService.Domain.Currencies;

public class CurrencyRate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
}
