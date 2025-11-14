
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Interfaces;

namespace Services;

public class LMStudioApi : ILMStudioApi
{
    private readonly HttpClient _client;
    private static readonly string model = "openai/llama-3.2-3b-instruct";

    public LMStudioApi()
    {
        _client = new HttpClient
        {
            BaseAddress = new Uri("http://127.0.0.1:1234/v1/")
        };
    }

    public Task<HttpResponseMessage> Models() =>
        _client.GetAsync("models");

    public Task<HttpResponseMessage> Responses(string input, string reasoningEffort)
    {
        var body = new
        {
            model,
            input,
            reasoning = new { reasoningEffort }
        };

        string json = JsonSerializer.Serialize(body);

        return _client.PostAsync(
            "responses",
            new StringContent(json, Encoding.UTF8, "application/json")
        );
    }
}

