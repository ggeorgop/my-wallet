using System.Globalization;
using System.Xml.Linq;
using WalletApi.Ecb.Interfaces;
using WalletApi.Ecb.Models;

namespace WalletApi.Ecb;

/// <summary>
/// HTTP client that fetches and parses the ECB daily exchange rate XML feed.
/// </summary>
public class EcbExchangeRateClient : IEcbExchangeRateClient
{
    private const string EcbEndpoint = "https://www.ecb.europa.eu/stats/eurofxref/eurofxref-daily.xml";

    private static readonly XNamespace GesmesNs = "http://www.gesmes.org/xml/2002-08-01";
    private static readonly XNamespace EurofxrefNs = "http://www.ecb.int/vocabulary/2002-08-01/eurofxref";

    private readonly HttpClient _httpClient;

    public EcbExchangeRateClient(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<ExchangeRateEnvelope> GetDailyRatesAsync(CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.GetStringAsync(EcbEndpoint, cancellationToken);
        return ParseXml(response);
    }

    private static ExchangeRateEnvelope ParseXml(string xml)
    {
        var doc = XDocument.Parse(xml);

        var rootCube = doc.Root?
            .Element(EurofxrefNs + "Cube")
            ?? throw new InvalidOperationException("Invalid ECB XML: missing root Cube element.");

        var timeCube = rootCube
            .Element(EurofxrefNs + "Cube")
            ?? throw new InvalidOperationException("Invalid ECB XML: missing time Cube element.");

        var timeAttribute = timeCube.Attribute("time")?.Value
            ?? throw new InvalidOperationException("Invalid ECB XML: missing time attribute.");

        var date = DateOnly.Parse(timeAttribute, CultureInfo.InvariantCulture);

        var rates = timeCube
            .Elements(EurofxrefNs + "Cube")
            .Select(element =>
            {
                var currency = element.Attribute("currency")?.Value
                    ?? throw new InvalidOperationException("Invalid ECB XML: missing currency attribute.");

                var rateStr = element.Attribute("rate")?.Value
                    ?? throw new InvalidOperationException($"Invalid ECB XML: missing rate attribute for {currency}.");

                var rate = decimal.Parse(rateStr, CultureInfo.InvariantCulture);

                return new ExchangeRate(currency, rate);
            })
            .ToList()
            .AsReadOnly();

        return new ExchangeRateEnvelope
        {
            Date = date,
            BaseCurrency = "EUR",
            Rates = rates
        };
    }
}
