using Microsoft.AspNetCore.Mvc;
using NewsApi.Models;

namespace NewsApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NewsApiController : ControllerBase
{
    private readonly IHttpClientFactory _httpClientFactory;

    public NewsApiController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    [HttpPost]
    public async Task<IActionResult> CreateNews([FromBody] NewsDto newsDto)
    {
        try
        {
            var client = _httpClientFactory.CreateClient();
            // Point to your main Umbraco API (adjust URL as needed)
            client.BaseAddress = new Uri("https://localhost:5001/");

            var response = await client.PostAsJsonAsync("api/newsapi", newsDto);

            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<object>();
                return Ok(result);
            }
            else
            {
                var error = await response.Content.ReadAsStringAsync();
                return StatusCode((int)response.StatusCode, new { Message = "Failed to create news", Error = error });
            }
        }
        catch (Exception ex)
        {
            return StatusCode(500, new { Message = "Error communicating with main API", Error = ex.Message });
        }
    }

    [HttpGet("status")]
    public IActionResult GetStatus()
    {
        return Ok(new
        {
            Message = "NewsApi proxy service is running",
            Timestamp = DateTime.UtcNow,
            Note = "This service proxies requests to the main Umbraco API at https://localhost:5001"
        });
    }
}