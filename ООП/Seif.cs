public class Seif
{
    private readonly FileStor _storage = new();
    private readonly List<Zapis> _entries;
    private int _nextId;

    public Seif()
    {
        _entries = _storage.Load();
        _nextId = _entries.Any() ? _entries.Max(p => p.Id) + 1 : 1;
    }

    public IEnumerable<object> GetAllMasked() =>
        _entries.Select(p => new { p.Id, p.Site, p.Login, Password = "*****" });

    public Zapis? GetDecrypted(int id)
    {
        var e = _entries.FirstOrDefault(p => p.Id == id);
        if (e is null) return null;
        return new Zapis
        {
            Id = e.Id,
            Site = e.Site,
            Login = e.Login,
            Password = Shifr.Decrypt(e.Password)
        };
    }

    public int Add(NovZapis req)
    {
        var entry = new Zapis
        {
            Id = _nextId++,
            Site = req.Site,
            Login = req.Login,
            Password = Shifr.Encrypt(req.Password)
        };
        _entries.Add(entry);
        _storage.Save(_entries);
        return entry.Id;
    }

    public bool Delete(int id)
    {
        var removed = _entries.RemoveAll(p => p.Id == id);
        if (removed > 0) _storage.Save(_entries);
        return removed > 0;
    }

    public bool CheckMaster(string input) => input == Nastroyki.MasterPassword;
}