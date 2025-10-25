using System.Security.Cryptography;
using System.Text;

namespace Block_Chain.Models;

public class Block
{
    public int Index { get; set; }
    public string Data { get; set; }
    
    public DateTime TimeStamp { get; set; }
    public string PrevHash { get; set; }
    public string Hash { get; set; }

    public Block(int index, string data, string prevHash)
    {
        Index = index;
        Data = data;
        PrevHash = prevHash;
        TimeStamp = DateTime.Now;
        Hash = ComputeHash();
    }

    public string ComputeHash()
    {
        var raw = Index +  Data +   PrevHash + TimeStamp.ToString("O");
        using (var sha = SHA256.Create())
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(raw));
            return BitConverter.ToString(bytes).Replace("-", "");
        }
    }
}