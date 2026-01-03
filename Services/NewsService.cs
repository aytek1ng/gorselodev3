using System.Text.RegularExpressions;
using Newtonsoft.Json.Linq;
using gorselodev3.Models;

namespace gorselodev3.Services;

public class NewsService
{
    private readonly HttpClient _httpClient;

    public NewsService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<List<NewsItem>> GetNewsAsync(string categoryRssUrl)
    {
        // Use rss2json to convert RSS to JSON
        string url = $"https://api.rss2json.com/v1/api.json?rss_url={categoryRssUrl}";
        
        try 
        {
            var response = await _httpClient.GetStringAsync(url);
            var json = JObject.Parse(response);

            if (json["status"]?.ToString() != "ok")
                return new List<NewsItem>();

            var items = json["items"] as JArray;
            if (items == null) return new List<NewsItem>();

            return items.Select(item => 
            {
                // Prefer description for this feed as content often duplicates title/date
                string rawDesc = item["description"]?.ToString();
                if (string.IsNullOrWhiteSpace(rawDesc))
                {
                    rawDesc = item["content"]?.ToString();
                }

                // Clean HTML
                string cleanDesc = StripHtml(rawDesc);

                return new NewsItem
                {
                    Title = item["title"]?.ToString(),
                    Link = item["link"]?.ToString(),
                    Description = cleanDesc,
                    PubDate = DateTime.TryParse(item["pubDate"]?.ToString(), out var date) ? date : DateTime.Now,
                    // rss2json often puts the image in 'thumbnail' or 'enclosure'
                    ImageUrl = !string.IsNullOrWhiteSpace(item["thumbnail"]?.ToString())
                        ? item["thumbnail"]?.ToString()
                        : item["enclosure"]?["link"]?.ToString()
                };
            }).ToList();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"RSS Error: {ex.Message}");
            return new List<NewsItem>();
        }
    }

    private string StripHtml(string input)
    {
        if (string.IsNullOrEmpty(input)) return string.Empty;
        // Decode HTML entities (e.g., &quot;, &lt;)
        input = System.Net.WebUtility.HtmlDecode(input);
        // Remove HTML tags - Singleline mode to handle multi-line tags
        return Regex.Replace(input, "<.*?>", string.Empty, RegexOptions.Singleline).Trim();
    }
}