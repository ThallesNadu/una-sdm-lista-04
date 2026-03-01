using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main(string[] args)
    {
        using HttpClient client = new HttpClient();

        try
        {
            string url = "https://api.adviceslip.com/advice";

            HttpResponseMessage response = await client.GetAsync(url);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            AdviceResponse? adviceResponse =
                JsonSerializer.Deserialize<AdviceResponse>(json, options);

            if (adviceResponse != null)
            {
                Console.WriteLine("Advice ID: " + adviceResponse.Slip.Id);
                Console.WriteLine("Advice: " + adviceResponse.Slip.Advice);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Erro: " + ex.Message);
        }
    }
}