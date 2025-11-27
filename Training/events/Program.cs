
public class ThePrimagen
{
    public event EventHandler<NewVideoEventArgs> VideoNotification;

    public void OnVideoUpload(NewVideoEventArgs eventArgs)
    {
        VideoNotification.Invoke(this, eventArgs);
    }
}

public class NewVideoEventArgs : EventArgs
{
    public string Name { get; set; }
    public string Description { get; set; }
}

public class LiterallyMe
{
    public EventHandler<NewVideoEventArgs> NotificatoinRecieved;

    public string Name { get; set; }
}

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Hewoooo:333");

        ThePrimagen prime = new();
        LiterallyMe me1 = new()
        {
            Name = "Luka",
            NotificatoinRecieved = (o, ea) => Console.WriteLine($"Notificatoin Recieved from {ea.Name} using object {o.ToString()} and I would LOOOVE TO WATCH THIS!")
        };

        LiterallyMe me2 = new()
        {
            Name = "Luka",
            NotificatoinRecieved = (o, ea) => Console.WriteLine($"Notificatoin Recieved from {ea.Name} using object {o.ToString()} brah idc")
        };


        prime.VideoNotification += me2.NotificatoinRecieved;
        prime.VideoNotification += me1.NotificatoinRecieved;

        prime.OnVideoUpload(new NewVideoEventArgs()
        {
            Name = "Luka",
            Description = "Lukacho"
        });


        prime.VideoNotification -= me1.NotificatoinRecieved;


        prime.OnVideoUpload(new NewVideoEventArgs()
        {
            Name = "lukito",
            Description = "ehhhhh"
        });

    }
}
