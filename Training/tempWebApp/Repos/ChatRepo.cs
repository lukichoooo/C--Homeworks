using Interfaces;

namespace Repos;

public class ChatRepo : IRepo
{
    public List<string> Messages { get; set; } = new List<string>();

    public void Save()
    {
        throw new NotImplementedException();
    }
}
