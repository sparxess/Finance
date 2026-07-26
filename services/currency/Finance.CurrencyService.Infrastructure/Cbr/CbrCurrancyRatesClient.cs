using Finance.CurrencyService.Application;
using System.Globalization;
using System.Text;
using System.Xml.Linq;

namespace Finance.CurrencyService.Infrastructure.Cbr;

public class CbrCurrancyRatesClient(HttpClient httpClient) : ICbrCurrancyRatesClient
{
    private static readonly Encoding Windows1251 = Encoding.GetEncoding("windows-1251");

    public async Task<IReadOnlyList<CbrCurrencyRate>> GetCurrancyRatesAsync(CancellationToken cancellationToken)
    {
        var bytes = await httpClient.GetByteArrayAsync(string.Empty, cancellationToken);
        var xml = Windows1251.GetString(bytes);
        var document = XDocument.Parse(xml);

        var rates = new List<CbrCurrencyRate>();
        foreach (var valute in document.Root?.Elements("Valute") ?? Enumerable.Empty<XElement>())
        {
            var name = valute.Element("Name")?.Value;
            var vunitRateText = valute.Element("VunitRate")?.Value;

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(vunitRateText))
            {
                continue;
            }

            var normalizedRateText = vunitRateText.Replace(',', '.');

            var rate = decimal.Parse(
                normalizedRateText,
                NumberStyles.Float,
                CultureInfo.InvariantCulture
            );

            rates.Add(new CbrCurrencyRate(name, rate));
        }

        return rates;
    }
}
