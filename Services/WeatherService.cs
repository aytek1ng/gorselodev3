using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Text.Json;

namespace gorselodev3.Services;

public class WeatherService
{
    private readonly HttpClient _httpClient;
    private const string CentersUrl = "https://servis.mgm.gov.tr/web/merkezler?sorgu=";
    private const string ForecastUrl = "https://servis.mgm.gov.tr/web/tahminler/gunluk?istno=";
    private readonly string _savedCitiesFile;

    public WeatherService()
    {
        _httpClient = new HttpClient();
        // MGM Headers
        _httpClient.DefaultRequestHeaders.Add("Origin", "https://www.mgm.gov.tr");
        _httpClient.DefaultRequestHeaders.Add("Referer", "https://www.mgm.gov.tr/");
        _httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/91.0.4472.124 Safari/537.36");
        
        // Use the application's base directory (where the .exe is)
        _savedCitiesFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "saved_cities.json");
    }

    public string ConvertTurkishChars(string text)
    {
        if (string.IsNullOrEmpty(text)) return "";
        text = text.ToUpper(System.Globalization.CultureInfo.CurrentCulture);
        return text.Replace('Ç', 'C')
                   .Replace('Ğ', 'G')
                   .Replace('İ', 'I')
                   .Replace('Ö', 'O')
                   .Replace('Ş', 'S')
                   .Replace('Ü', 'U');
    }

    public async Task<int?> GetCityIdAsync(string cityName)
    {
        try 
        {
            var response = await _httpClient.GetStringAsync(CentersUrl + System.Net.WebUtility.UrlEncode(cityName));
            var json = JArray.Parse(response);

            // 1. Try exact province match (il matches, ilce is empty)
            foreach (var item in json)
            {
                var il = item["il"]?.ToString();
                var ilce = item["ilce"]?.ToString();
                
                if (string.Equals(il, cityName, StringComparison.CurrentCultureIgnoreCase) && string.IsNullOrEmpty(ilce))
                {
                    return (int?)item["merkezId"];
                }
            }

            // 2. Try exact district match
            foreach (var item in json)
            {
                var ilce = item["ilce"]?.ToString();
                if (string.Equals(ilce, cityName, StringComparison.CurrentCultureIgnoreCase))
                {
                    return (int?)item["merkezId"];
                }
            }

            // 3. Fallback to first result if any
            if (json.Count > 0)
            {
                return (int?)json[0]["merkezId"];
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching cities: {ex.Message}");
        }
        return null;
    }

    public async Task<string> GetForecastAsync(int centerId)
    {
        try 
        {
            var response = await _httpClient.GetStringAsync(ForecastUrl + centerId);
            var json = JArray.Parse(response);
            if (json.Count > 0)
            {
                var today = json[0];
                var min = today["enDusukGun1"]?.ToString();
                var max = today["enYuksekGun1"]?.ToString();
                var hadise = today["hadiseGun1"]?.ToString(); // Weather code
                return $"En Düşük: {min}°C, En Yüksek: {max}°C (Kod: {hadise})";
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error fetching forecast: {ex.Message}");
        }
        return "Bilgi alınamadı.";
    }

    public async Task SaveCityAsync(string cityName)
    {
        var cities = await GetSavedCitiesAsync();
        // Check case-insensitive
        if (!cities.Any(c => string.Equals(c, cityName, StringComparison.OrdinalIgnoreCase)))
        {
            cities.Add(cityName);
            var json = System.Text.Json.JsonSerializer.Serialize(cities);
            await File.WriteAllTextAsync(_savedCitiesFile, json);
        }
    }

    public async Task RemoveCityAsync(string cityName)
    {
        var cities = await GetSavedCitiesAsync();
        var itemToRemove = cities.FirstOrDefault(c => string.Equals(c, cityName, StringComparison.OrdinalIgnoreCase));
        if (itemToRemove != null)
        {
            cities.Remove(itemToRemove);
            var json = System.Text.Json.JsonSerializer.Serialize(cities);
            await File.WriteAllTextAsync(_savedCitiesFile, json);
        }
    }

    public async Task<List<string>> GetSavedCitiesAsync()
    {
        // If writable file does not exist, initialize it from the bundled asset
        if (!File.Exists(_savedCitiesFile))
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync("saved_cities.json");
                using var reader = new StreamReader(stream);
                var jsonContent = await reader.ReadToEndAsync();
                
                // Save to writable location
                await File.WriteAllTextAsync(_savedCitiesFile, jsonContent);
                
                return System.Text.Json.JsonSerializer.Deserialize<List<string>>(jsonContent) ?? new List<string>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error initializing default cities: {ex.Message}");
                // Fallback to empty list if something goes wrong
                return new List<string>();
            }
        }
        
        try 
        {
            var json = await File.ReadAllTextAsync(_savedCitiesFile);
            return System.Text.Json.JsonSerializer.Deserialize<List<string>>(json) ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }
}