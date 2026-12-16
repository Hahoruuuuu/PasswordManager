using System.Text.Json;

public class FileStor
{
    private static readonly JsonSerializerOptions Options = new() { WriteIndented = true };

    public List<Zapis> Load()
    {
        if (!File.Exists(Nastroyki.StorageFile)) return new List<Zapis>();
        var json = File.ReadAllText(Nastroyki.StorageFile);
        return JsonSerializer.Deserialize<List<Zapis>>(json) ?? new List<Zapis>();
    }

    public void Save(List<Zapis> entries)
    {
        File.WriteAllText(Nastroyki.StorageFile, JsonSerializer.Serialize(entries, Options));
    }
}