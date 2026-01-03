using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using gorselodev3.Models;

namespace gorselodev3.Services;

public class CurrencyService
{
    private const string ApiUrl = "https://finans.truncgil.com/today.json";
    private readonly HttpClient _httpClient;

    public CurrencyService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<CurrencyRate>> GetRatesAsync()
    {
        // Add a User-Agent to avoid 403 Forbidden
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64)");
        
        var response = await _httpClient.GetStringAsync(ApiUrl);
        var json = JObject.Parse(response);
        var list = new List<CurrencyRate>();

        foreach (var item in json)
        {
            if (item.Key == "Update_Date") continue;
            
            // Some keys are weird, ensure we have an object
            if (item.Value is JObject val)
            {
                var change = val["Değişim"]?.ToString() ?? "-";
                var color = change.Contains("-") ? "Red" : "Green";

                list.Add(new CurrencyRate 
                {
                    Name = item.Key.Replace("-", " "), // Format name if needed
                    Buying = val["Alış"]?.ToString() ?? "-",
                    Selling = val["Satış"]?.ToString() ?? "-",
                    Change = change,
                    ChangeColor = color
                });
            }
        }
        return list;
    }
}