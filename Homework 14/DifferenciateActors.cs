
interface IActor
{
    void Act();
}

interface IDifferenciateActors
{
    bool isRealActor(IActor actor);
    bool isFakeActor(IActor actor);
}

class DifferenciateActorsImpl : IDifferenciateActors
{
    public bool isRealActor(IActor actor)
    {
        return actor is RealActor;
    }
    public bool isFakeActor(IActor actor)
    {
        return actor is FakeActor;
    }
}

class RealActor : IActor
{
    public void ActInComplexScene()
    {
        Console.WriteLine("Acting in a complex scene");
    }
    public void Act()
    {
        Console.WriteLine("Acting as a real actor");
    }
}

class FakeActor : IActor
{
    public void Act()
    {
        Console.WriteLine("Acting as a fake actor, in order to trick the audience");
    }
}