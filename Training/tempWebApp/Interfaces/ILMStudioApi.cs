namespace Interfaces;

public interface ILMStudioApi
{
    public Task<HttpResponseMessage> Models();
    public Task<HttpResponseMessage> Responses(string input, string reasoning);

}
