namespace Finance.CurrencyService.Worker.Options;

public class CbrOptions
{
    public const string SectionName = "Cbr";

    public string Url { get; set; } = "http://www.cbr.ru/scripts/XML_daily.asp";
    public string Cron { get; set; } = "0 0/30 * * * ?";
}
