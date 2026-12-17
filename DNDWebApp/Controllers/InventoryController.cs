using System.Security.Claims;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.ViewModels;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DNDWebApp.Controllers
{
    [Authorize]
    public class InventoryController : Controller
    {
        private readonly DnDContext _context;
        private readonly InventoryService _inventoryService;

        public InventoryController(DnDContext context, InventoryService inventoryService)
        {
            _context = context;
            _inventoryService = inventoryService;
        }

        private string? GetCurrentUserId() => User.FindFirstValue(ClaimTypes.NameIdentifier);

        public IActionResult Index(string? playerId = null)
        {
            var targetPlayerId = playerId ?? GetCurrentUserId();

            if (string.IsNullOrEmpty(targetPlayerId))
            {
                TempData["StatusMessage"] = "No logged-in user found.";
                return View(BuildEmptySlots());
            }

            var player = _context.Player.FirstOrDefault(p => p.UserId == targetPlayerId);
            if (player == null)
            {
                TempData["StatusMessage"] = $"Player {targetPlayerId} not found. Seed a player first.";
                ViewBag.PlayerId = targetPlayerId;
                return View(BuildEmptySlots());
            }

            var rows = _context.Inventory
                .Where(i => i.UserId == targetPlayerId)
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
                string? description = null;

                if (inv.IsConsumable)
                {
                    itemType = "Consumable";
                    var consumable = _context.Consumable.FirstOrDefault(c => c.Id == inv.ItemId);
                    itemName = consumable?.Name ?? inv.ItemId;
                    if (consumable != null)
                    {
                        var effects = new List<string>();
                        if (consumable.HealAmount != 0) effects.Add($"Heal: +{consumable.HealAmount}");
                        if (consumable.StrBuff != 0) effects.Add($"STR: +{consumable.StrBuff}");
                        if (consumable.DexBuff != 0) effects.Add($"DEX: +{consumable.DexBuff}");
                        if (consumable.IntBuff != 0) effects.Add($"INT: +{consumable.IntBuff}");
                        if (consumable.ConBuff != 0) effects.Add($"CON: +{consumable.ConBuff}");

                        description = effects.Count > 0
                            ? string.Join(", ", effects)
                            : "No effect";
                    }
                }
                else if (inv.IsWeapon)
                {
                    itemType = "Weapon";
                    var weapon = _context.Weapon.FirstOrDefault(w => w.Id == inv.ItemId);
                    itemName = weapon?.Name ?? inv.ItemId;
                    if (weapon != null)
                        description = $"ATK: {weapon.BaseAtkDmg} | SPD: {weapon.BaseAtkSpd}";
                }
                else if (inv.IsArmor)
                {
                    itemType = "Armor";
                    var armor = _context.Armor.FirstOrDefault(a => a.Id == inv.ItemId);
                    itemName = armor?.Name ?? inv.ItemId;
                    if (armor != null)
                        description = $"DEF: {armor.BaseDef} | HP: +{armor.BaseHpAdd}";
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
                    IsConsumable = inv.IsConsumable,
                    Description = description
                });
            }

            ViewBag.PlayerId = targetPlayerId;
            return View(slots);
        }

        [HttpPost]
        public IActionResult UseConsumable(string? playerId, int slotNumber)
        {
            var targetPlayerId = playerId ?? GetCurrentUserId();
            if (string.IsNullOrEmpty(targetPlayerId))
                return RedirectToAction(nameof(Index));

            var player = _context.Player.FirstOrDefault(p => p.UserId == targetPlayerId);
            if (player == null)
                return RedirectToAction(nameof(Index), new { playerId = targetPlayerId });

            bool used = _inventoryService.UseConsumable(targetPlayerId, slotNumber, player.MaxHp);
            TempData["StatusMessage"] = used
                ? $"Used item in Slot {slotNumber}."
                : $"Could not use item in Slot {slotNumber}.";

            return RedirectToAction(nameof(Index), new { playerId = targetPlayerId });
        }

        [HttpPost]
        public IActionResult EquipWeapon(string? playerId, string weaponId)
        {
            var targetPlayerId = playerId ?? GetCurrentUserId();
            if (string.IsNullOrEmpty(targetPlayerId))
                return RedirectToAction(nameof(Index));

            _inventoryService.EquipWeapon(targetPlayerId, weaponId);
            TempData["StatusMessage"] = "Weapon equipped.";

            return RedirectToAction(nameof(Index), new { playerId = targetPlayerId });
        }

        [HttpPost]
        public IActionResult EquipArmor(string? playerId, string armorId)
        {
            var targetPlayerId = playerId ?? GetCurrentUserId();
            if (string.IsNullOrEmpty(targetPlayerId))
                return RedirectToAction(nameof(Index));

            _inventoryService.EquipArmor(targetPlayerId, armorId);
            TempData["StatusMessage"] = "Armor equipped.";

            return RedirectToAction(nameof(Index), new { playerId = targetPlayerId });
        }

        [HttpPost]
        public IActionResult RemoveItem(string? playerId, int slotNumber)
        {
            var targetPlayerId = playerId ?? GetCurrentUserId();
            if (string.IsNullOrEmpty(targetPlayerId))
                return RedirectToAction(nameof(Index));

            var slot = _context.Inventory.FirstOrDefault(i => i.UserId == targetPlayerId && i.SlotNumber == slotNumber);
            if (slot != null)
            {
                _context.Inventory.Remove(slot);
                _context.SaveChanges();
                TempData["StatusMessage"] = $"Removed item from Slot {slotNumber}.";
            }

            return RedirectToAction(nameof(Index), new { playerId = targetPlayerId });
        }

        private static List<InventorySlotViewModel> BuildEmptySlots() =>
            Enumerable.Range(1, 8)
                .Select(n => new InventorySlotViewModel { SlotNumber = n, IsEmpty = true })
                .ToList();
    }
}