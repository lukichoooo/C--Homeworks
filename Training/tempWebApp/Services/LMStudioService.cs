
using Models;
using System.Text.Json;
using Interfaces;

namespace Services;

public class LMStudioService : ILMStudioService
{
    private readonly ILMStudioApi _api;

    public LMStudioService(ILMStudioApi api)
    {
        _api = api;
    }


    public async Task<string> Chat(string message)
    {
        var response = await _api.Responses(message, "low");
        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonSerializer.Deserialize<LmResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return doc?.output?[0].content?[0].text ?? "";
    }


    public async Task<string> DeepThink(string message)
    {
        var response = await _api.Responses(message, "high");
        var json = await response.Content.ReadAsStringAsync();

        var doc = JsonSerializer.Deserialize<LmResponse>(
            json,
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
        );

        return doc?.output?[0].content?[0].text ?? "";
    }
}

