using System.Net.Http.Json;
using System.Text.Json;

namespace TranslateWebPage.Services; // 👈 حتماً با اسم پروژه یکی باشد (TranslateWebPage)

public class TranslateService
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public TranslateService(HttpClient httpClient, IConfiguration config)
    {
        _httpClient = httpClient;
        _apiKey = config["DeepL:ApiKey"]!;
    }

    public async Task<string> TranslateAsync(string text, string targetLang = "DE")
    {
        var request = new { text = new[] { text }, target_lang = targetLang };

        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Add("Authorization", $"DeepL-Auth-Key {_apiKey}");

        var response = await _httpClient.PostAsJsonAsync("https://api-free.deepl.com/v2/translate", request);
        Console.WriteLine($"Response status: {response.StatusCode}");

        response.EnsureSuccessStatusCode();

        var json = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"Response body: {json}");

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("translations")[0].GetProperty("text").GetString()!;
    }
}
