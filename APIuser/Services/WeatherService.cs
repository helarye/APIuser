using System.Net.Http.Json;

using APIuser.Models;

public class WeatherService
{
    private readonly HttpClient _httpClient;

    public WeatherService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }


    public async Task<IEnumerable<WeatherForecast>> GetForecastsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<IEnumerable<WeatherForecast>>("https://localhost:7273/api/WeatherNow");
        return response ?? Enumerable.Empty<WeatherForecast>();
    }
}