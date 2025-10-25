using Block_Chain.Models;

namespace Block_Chain.Services;

public class BlockChainService
{
    public List<Block> Chain { get; set; } = new List<Block>();
    public HashSet<int> EditedBlocks { get; set; } = new HashSet<int>();
    public bool IsTampered { get; set; } = false;

    public BlockChainService()
    {
        Chain.Add(new Block(0, "Генезис блок", ""));
    }

    public void AddBlock(string data)
    {
        var prevBlock = Chain[^1];
        var newBlock = new Block(Chain.Count, data, prevBlock.Hash);
        Chain.Add(newBlock);
    }

    public void UpdateBlock(int index, string newData)
    {
        var block = Chain.Find(b => b.Index == index);
        if (block != null)
        {
            block.Data = newData;
            block.TimeStamp = DateTime.Now;
            block.Hash = block.ComputeHash();
            EditedBlocks.Add(index);

            IsTampered = true;

            for (int i = index + 1; i < Chain.Count; i++)
            {
                var current = Chain[i];
                var prev = Chain[i - 1];
                current.PrevHash = prev.Hash;
                current.Hash = current.ComputeHash();
            }
        }
    }

    public bool IsValid(out string message)
    {
        message = "";

        if (IsTampered)
        {
            message = "Порушено цілісність ланцюга блоків.";
            return false;
        }

        for (int i = 1; i < Chain.Count; i++)
        {
            var current = Chain[i];
            var prev = Chain[i - 1];

            if (current.PrevHash != prev.Hash)
            {
                IsTampered = true;
                message = "Порушено цілісність ланцюга блоків.";
                return false;
            }
            if (current.Hash != current.ComputeHash())
            {
                IsTampered = true;
                message = "Порушено цілісність ланцюга блоків.";
                return false;
            }
        }
        return true;
    }

    public Block? FindBlock(string query)
    {
        if (int.TryParse(query, out int index))
            return Chain.Find(b => b.Index == index);

        return Chain.Find(b => b.Hash.Equals(query, StringComparison.OrdinalIgnoreCase));
    }
}