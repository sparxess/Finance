namespace Finance.FinanceService.Application;

public class CurrencyRateDto
{
    public int CurrencyId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Rate { get; set; }
}
