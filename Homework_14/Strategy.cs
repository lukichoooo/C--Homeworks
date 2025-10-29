using System;
using System.IO;
using System.IO.Compression;

namespace FileHandlerSystem
{

    internal interface IFileHandler
    {
        void HandleFile(string fileName, string srcPath, string backupPath);
    }

    internal interface IFileHandlerProvider
    {
        IFileHandler GetFileHandler(string fileName);
    }


    internal class ZipHandler : IFileHandler
    {
        public void HandleFile(string fileName, string srcPath, string backupPath)
        {
            string srcFile = Path.Combine(srcPath, fileName);
            string destDir = Path.Combine(backupPath, Path.GetFileNameWithoutExtension(fileName));

            if (!Directory.Exists(destDir))
                Directory.CreateDirectory(destDir);

            ZipFile.ExtractToDirectory(srcFile, destDir, overwriteFiles: true);
            Console.WriteLine($"Extracted {fileName} to {destDir}");
        }
    }

    internal class JsonHandler : IFileHandler
    {
        public void HandleFile(string fileName, string srcPath, string backupPath)
        {
            string srcFile = Path.Combine(srcPath, fileName);
            string[] lines = File.ReadAllLines(srcFile);

            Console.WriteLine($"Contents of {fileName}:");
            foreach (string line in lines)
                Console.WriteLine(line);
        }
    }

    internal class TxtHandler : IFileHandler
    {
        public void HandleFile(string fileName, string srcPath, string backupPath)
        {
            string srcFile = Path.Combine(srcPath, fileName);
            if (File.Exists(srcFile))
            {
                File.Delete(srcFile);
                Console.WriteLine($"{fileName} deleted from source.");
            }
        }
    }


    internal class FileHandlerProvider : IFileHandlerProvider
    {
        private readonly IFileHandler _zipHandler = new ZipHandler();
        private readonly IFileHandler _jsonHandler = new JsonHandler();
        private readonly IFileHandler _txtHandler = new TxtHandler();

        public IFileHandler GetFileHandler(string fileName)
        {
            return Path.GetExtension(fileName).ToLower() switch
            {
                ".zip" => _zipHandler,
                ".json" => _jsonHandler,
                ".txt" => _txtHandler,
                _ => throw new NotSupportedException("Unsupported file type.")
            };
        }
    }


    public class FileHandlerFacade
    {
        private readonly IFileHandlerProvider _provider = new FileHandlerProvider();
        private readonly string _srcPath = Path.Combine(Environment.CurrentDirectory, "src");
        private readonly string _backupPath = Path.Combine(Environment.CurrentDirectory, "backup");

        public FileHandlerFacade()
        {
            Directory.CreateDirectory(_srcPath);
            Directory.CreateDirectory(_backupPath);
        }

        public void HandleFile(string fileName)
        {
            var handler = _provider.GetFileHandler(fileName);
            handler.HandleFile(fileName, _srcPath, _backupPath);
        }
    }

}
