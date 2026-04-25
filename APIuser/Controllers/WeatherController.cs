using APIuser.Models;
using Microsoft.AspNetCore.Mvc;

public class WeatherController : Controller
{
    private readonly WeatherService _weatherService;

    public WeatherController(WeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    public async Task<IActionResult> Index()
    {
        var forecasts = await _weatherService.GetForecastsAsync();
        return View(forecasts);
    }
}

//public class WeatherController : ControllerBase
//{
//    private readonly YourService _service;

//    public WeatherController(YourService service)
//    {
//        _service = service;
//    }

//    [HttpGet("external-forecasts")]
//    public async Task<IEnumerable<WeatherForecast>> GetExternalForecasts()
//    {
//        return await _service.GetForecastsAsync();
//    }
//}
