using NeuroInk;
using NeuroInk.Shared.Models; // Трэба будзе дадаць спасылку на мадэлі

using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;

public class InkSender
{
    private static readonly HttpClient _httpClient = new HttpClient();

    public async Task SendStrokeAsync(StrokeData stroke)
    {
        try
        {
            var response = await _httpClient.PostAsJsonAsync("http://localhost:5275/api/ink", stroke);
            response.EnsureSuccessStatusCode(); // Гэта дапаможа ўбачыць памылку, калі сервер верне 404 ці 500
            System.Diagnostics.Debug.WriteLine("Сервер адказаў: " + response.StatusCode);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine("ПАМЫЛКА АДПРАЎКІ: " + ex.Message);
        }
    }
}
