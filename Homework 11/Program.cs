
using System.Threading.Tasks;
using System.IO;
using System;
using System.Xml;
using System.Text.Json.Nodes;
using System.Text.Json;
using System.Collections.Generic;

class MainClass
{
    public static async Task Main(string[] args)
    {
        // 1

        // if (!Path.Exists("input.txt"))
        // {
        //     File.Create("input.txt");
        // }

        // string userInput = Console.ReadLine();
        // await File.AppendAllTextAsync("input.txt", userInput + Environment.NewLine);

        // string lastLine = "";
        // await foreach (var line in File.ReadLinesAsync("input.txt"))
        // {
        //     lastLine = line;
        // }
        // Console.WriteLine(lastLine);




        // // 2

        // int n = int.Parse(Console.ReadLine());
        // if (!Path.Exists("output.txt"))
        // {
        //     File.Create("output.txt");
        // }
        // using (StreamWriter sw = new StreamWriter("output.txt"))
        // {
        //     for (int i = 1; i <= n; i++)
        //     {
        //         sw.WriteLine($"{i} x {n} = {i * n}");
        //     }
        // }



        // 3

        // int n = int.Parse(Console.ReadLine());
        // string text = Console.ReadLine();

        // int breakPoint = text.Length / n;
        // List<string> arr = new List<string>();
        // for (int i = 0; i < n; ++i)
        // {
        //     arr.Add(text.Substring(i * breakPoint, breakPoint));
        // }

        // XmlDocument doc = new XmlDocument();
        // XmlElement root = doc.CreateElement("strings");
        // doc.AppendChild(root);

        // foreach (string s in arr)
        // {
        //     XmlNode node = doc.CreateElement("progra");
        //     node.InnerText = s;
        //     root.AppendChild(node);
        // }

        // doc.Save("output.xml");



        // 4

        // if (!File.Exists("input.json"))
        // {
        //     var newBday = new BirthDay
        //     {
        //         currentDate = new DateTime(2022, 6, 14),
        //         birthday = new DateTime(2022, 6, 20)
        //     };

        //     var options = new JsonSerializerOptions { WriteIndented = true };
        //     File.WriteAllText("input.json", JsonSerializer.Serialize(newBday, options));
        // }

        // string json = File.ReadAllText("input.json");
        // BirthDay bd = JsonSerializer.Deserialize<BirthDay>(json)!;

        // Console.WriteLine(bd.currentDate);
        // Console.WriteLine(bd.birthday);

        // int diff = (bd.currentDate - bd.birthday).Days;
        // Console.WriteLine($"difference: {diff}");




        // 5

        const int alphabetSize = 26;

        var options = new JsonSerializerOptions { WriteIndented = true };

        if (!File.Exists("input.json"))
        {
            inputJson newinput = new inputJson("ABCDEFGHIJKLMNOPQRSTUVWXYZ", 7);
            File.WriteAllText("input.json", JsonSerializer.Serialize(newinput, options));
        }

        string json = File.ReadAllText("input.json");
        inputJson input = JsonSerializer.Deserialize<inputJson>(json)!;

        string chiper = "";
        for (int i = 0; i < input.word.Length; i++)
        {
            chiper += (char)((int)(input.word[i] + input.key) % alphabetSize + 'a');
        }

        outputJson newoutput = new outputJson(chiper);
        File.WriteAllText("output.json", JsonSerializer.Serialize(newoutput, options));


    }
}

class inputJson
{
    public string word { get; set; }
    public int key { get; set; }

    public inputJson(string word = "", int key = 0)
    {
        this.word = word;
        this.key = key;
    }
}

class outputJson
{
    public string chiper { get; set; }

    public outputJson(string chiper = "")
    {
        this.chiper = chiper;
    }
}
class BirthDay
{
    public DateTime currentDate { get; set; }
    public DateTime birthday { get; set; }
}