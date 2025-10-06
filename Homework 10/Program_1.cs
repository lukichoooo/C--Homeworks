abstract class FileWorker
{
    public int MaxFileSize { get; set; }
    public abstract int FileSize { get; set; }

    public virtual void Read(string filePath)
    {
        Console.WriteLine($"Can write to {filePath} max storage {MaxFileSize}");
    }
    public virtual void Write(string filePath)
    {
        Console.WriteLine($"Can read from {filePath} max storage {MaxFileSize}");
    }
    public virtual void Edit(string filePath)
    {
        Console.WriteLine($"Can edit {filePath} max storage {MaxFileSize}");
    }
    public virtual void Delete(string filePath)
    {
        Console.WriteLine($"Can delete {filePath} max storage {MaxFileSize}");
    }
}
