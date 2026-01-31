using System;
using System.Text.Json;

public class Shiba
{

    public override string ToString()
{
    return $"{Name} ({Age}) - {Personality}";
}

    public string? Name { get; set;}
    public int Age {get; set;}
    public string? Personality {get; set;}
}

public class Program
{
    static void Main(string[] args)
    {
        Console.Clear();
    //Establishes options to be applied to the JSON file.
    var options = new JsonSerializerOptions();
    options.WriteIndented = true;

    //JSON
    var shibaJson = File.ReadAllText("Shiba.json");

    Shiba[] shibasFromJson = JsonSerializer.Deserialize<Shiba[]>(shibaJson);

    foreach (Shiba s in shibasFromJson)
        Console.WriteLine(s);
    }


}