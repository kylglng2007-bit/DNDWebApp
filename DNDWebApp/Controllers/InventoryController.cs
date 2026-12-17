using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.ViewModels;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Mvc;

namespace DNDWebApp.Controllers
{
    public class InventoryController : Controller
    {
        private readonly DnDContext _context;
        private readonly InventoryService _inventoryService;

        public InventoryController(DnDContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        public IActionResult Index(int playerId = 1)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            if (player == null)
            {
                TempData["StatusMessage"] = $"Player {playerId} not found. Seed a player first.";
                return View(BuildEmptySlots());
            }

            var rows = _context.Inventory
                .Where(i => i.UserId == playerId)
                .ToDictionary(i => i.SlotNumber);

            var slots = new List<InventorySlotViewModel>();
            for (int slotNum = 1; slotNum <= 8; slotNum++)
            {
                if (!rows.TryGetValue(slotNum, out var inv))
                {
                    slots.Add(new InventorySlotViewModel { SlotNumber = slotNum, IsEmpty = true });
                    continue;
                }

                string itemName = inv.ItemId;
                string itemType = "Item";

                if (inv.IsConsumable)
                {
                    itemType = "Consumable";
                    itemName = _context.Consumable.FirstOrDefault(c => c.Id == inv.ItemId)?.Name ?? inv.ItemId;
                }
                else if (inv.IsWeapon)
                {
                    itemType = "Weapon";
                    itemName = _context.Weapon.FirstOrDefault(w => w.Id == inv.ItemId)?.Name ?? inv.ItemId;
                }
                else if (inv.IsArmor)
                {
                    itemType = "Armor";
                    itemName = _context.Armor.FirstOrDefault(a => a.Id == inv.ItemId)?.Name ?? inv.ItemId;
                }

                slots.Add(new InventorySlotViewModel
                {
                    SlotNumber = slotNum,
                    IsEmpty = false,
                    ItemId = inv.ItemId,
                    ItemName = itemName,
                    ItemType = itemType,
                    IsWeapon = inv.IsWeapon,
                    IsArmor = inv.IsArmor,
                    IsConsumable = inv.IsConsumable
                });
            }

            ViewBag.PlayerId = playerId;
            return View(slots);
        }

        [HttpPost]
        public IActionResult UseConsumable(int playerId, int slotNumber)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            if (player == null)
                return RedirectToAction(nameof(Index), new { playerId });

            bool used = _inventoryService.UseConsumable(playerId, slotNumber, player.MaxHp);
            TempData["StatusMessage"] = used
                ? $"Used item in Slot {slotNumber}."
                : $"Could not use item in Slot {slotNumber}.";

            return RedirectToAction(nameof(Index), new { playerId });
        }

        [HttpPost]
        public IActionResult RemoveItem(int playerId, int slotNumber)
        {
            var slot = _context.Inventory.FirstOrDefault(i => i.UserId == playerId && i.SlotNumber == slotNumber);
            if (slot != null)
            {
                _context.Inventory.Remove(slot);
                _context.SaveChanges();
                TempData["StatusMessage"] = $"Removed item from Slot {slotNumber}.";
            }

            return RedirectToAction(nameof(Index), new { playerId });
        }

        private static List<InventorySlotViewModel> BuildEmptySlots() =>
            Enumerable.Range(1, 8)
                .Select(n => new InventorySlotViewModel { SlotNumber = n, IsEmpty = true })
                .ToList();
    }
}