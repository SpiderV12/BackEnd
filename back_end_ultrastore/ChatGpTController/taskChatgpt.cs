using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using Microsoft.AspNetCore.WebUtilities;
using OpenAI.Interfaces;
using OpenAI.ObjectModels.RequestModels;
using OpenAI.ObjectModels;
using System.Text.Json;

[AllowAnonymous]
[ApiController]
[Route("/api/[controller]")]
public class ChatGeminUsege : ControllerBase
{


    

    [HttpPost("CompareProduct")]
    public async Task<ActionResult> Ask([FromBody] ChatGeminMassce chatGeminMassce)
    {
        string apiKey = "***********";

string apiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-1.5-flash:generateContent";

      var requestBody = new ChatRequest
{
    contents = new Content[]
    {
        new Content
        {
            parts = new Part[]
            {
                new Part { text = chatGeminMassce.Massge }
            }
        }
    },
    generationConfig = new GenerationConfig
    {
        temperature = 0.9,
        candidateCount = 1,
        maxOutputTokens = 5000
    }
};
        string jsonRequest = JsonSerializer.Serialize(requestBody);

        using HttpClient client = new HttpClient();

        string requestUrl = $"{apiUrl}?key={apiKey}";

        HttpContent content = new StringContent(jsonRequest, Encoding.UTF8, "application/json");

        try
        {
            HttpResponseMessage response = await client.PostAsync(requestUrl, content);

            if (response.IsSuccessStatusCode)
            {
                string jsonResponse = await response.Content.ReadAsStringAsync();

                Console.WriteLine("Response JSON:");
                Console.WriteLine(jsonResponse);
                return Ok(jsonResponse);
            }
            else
            {
                Console.WriteLine($"Error: {response.StatusCode}");
                string errorDetails = await response.Content.ReadAsStringAsync();
                Console.WriteLine(errorDetails);
                return BadRequest(errorDetails);
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception:");
            Console.WriteLine(ex.Message);
                            return BadRequest(ex.Message);

        }     

    }
}