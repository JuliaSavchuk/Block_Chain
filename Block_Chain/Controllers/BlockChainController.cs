using System.Text.Json;
using Block_Chain.Models;
using Block_Chain.Services;
using Microsoft.AspNetCore.Mvc;

namespace Block_Chain.Controllers;

public class BlockChainController : Controller
{
     private static BlockChainService blockChainService = new BlockChainService();

    public IActionResult Index(string? searchQuery, string? integrityMessage)
    {
        ViewBag.Valid = blockChainService.IsValid(out string message);
        ViewBag.IntegrityMessage = message;
        ViewBag.EditedBlocks = blockChainService.EditedBlocks;

        if (!string.IsNullOrEmpty(searchQuery))
        {
            var foundBlock = blockChainService.FindBlock(searchQuery);
            ViewBag.FoundBlock = foundBlock;
        }

        ViewBag.IntegrityMessage = integrityMessage ?? ViewBag.IntegrityMessage;

        return View(blockChainService.Chain);
    }

    [HttpPost]
    public IActionResult Add(string data)
    {
        blockChainService.AddBlock(data);
        return RedirectToAction("Index");
    }

    public IActionResult Edit(int id)
    {
        var block = blockChainService.Chain.Find(b => b.Index == id);
        if (block == null) return NotFound();
        return View(block);
    }

    [HttpPost]
    public IActionResult Edit(int id, string data)
    {
        blockChainService.UpdateBlock(id, data);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Search(string searchQuery)
    {
        return RedirectToAction("Index", new { searchQuery });
    }

    public IActionResult Export()
    {
        var exportData = new
        {
            Chain = blockChainService.Chain,
            EditedBlocks = blockChainService.EditedBlocks,
            IsTampered = blockChainService.IsTampered
        };

        var json = JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
        var bytes = System.Text.Encoding.UTF8.GetBytes(json);
        return File(bytes, "application/json", "blockchain.json");
    }

    [HttpPost]
    public IActionResult Import(IFormFile file)
    {
        if (file != null && file.Length > 0)
        {
            using var reader = new StreamReader(file.OpenReadStream());
            var json = reader.ReadToEnd();
            try
            {
                var data = JsonSerializer.Deserialize<ExportData>(json);
                if (data != null && data.Chain != null && data.Chain.Count > 0)
                {
                    blockChainService.Chain = data.Chain;
                    blockChainService.EditedBlocks = data.EditedBlocks ?? new HashSet<int>();
                    blockChainService.IsTampered = data.IsTampered;

                    blockChainService.IsValid(out _);
                }
            }
            catch
            {
                return RedirectToAction("Index", new { integrityMessage = "Помилка імпорту JSON." });
            }
        }
        return RedirectToAction("Index");
    }

    private class ExportData
    {
        public List<Block> Chain { get; set; }
        public HashSet<int> EditedBlocks { get; set; }
        public bool IsTampered { get; set; }
    }
}