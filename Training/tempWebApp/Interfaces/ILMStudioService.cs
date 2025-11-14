namespace Interfaces;

public interface ILMStudioService
{
    public Task<string> Chat(string messeage);
    public Task<string> DeepThink(string messeage);
}
