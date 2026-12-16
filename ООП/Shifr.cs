using System.Security.Cryptography;
using System.Text;

public static class Shifr
{
    private static readonly byte[] Key =
        SHA256.HashData(Encoding.UTF8.GetBytes(Nastroyki.MasterPassword));

    public static string Encrypt(string plain)
    {
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.GenerateIV();
        using var enc = aes.CreateEncryptor();
        var plainBytes = Encoding.UTF8.GetBytes(plain);
        var cipher = enc.TransformFinalBlock(plainBytes, 0, plainBytes.Length);
        return Convert.ToBase64String(aes.IV.Concat(cipher).ToArray());
    }

    public static string Decrypt(string cipherBase64)
    {
        var data = Convert.FromBase64String(cipherBase64);
        using var aes = Aes.Create();
        aes.Key = Key;
        aes.IV = data.Take(16).ToArray();
        using var dec = aes.CreateDecryptor();
        var plain = dec.TransformFinalBlock(data.Skip(16).ToArray(), 0, data.Length - 16);
        return Encoding.UTF8.GetString(plain);
    }
}