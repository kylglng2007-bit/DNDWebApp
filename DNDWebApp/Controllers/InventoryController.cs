using System.Security.Claims;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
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

        public IActionResult Index() => RedirectToAction("Dashboard", "Story");

        [HttpGet]
        public IActionResult Panel()
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var player = _context.Player.FirstOrDefault(p => p.UserId == userId);
            var rows = _context.Inventory
                .Where(item => item.UserId == userId)
                .ToDictionary(item => item.SlotNumber);
            var model = new InventoryPanelViewModel
            {
                PlayerExists = player != null,
                PlayerName = player?.Name,
                Gold = player?.Gold ?? 0,
                CurrentHp = player?.CurrentHp ?? 0,
                MaxHp = player?.MaxHp ?? 0,
                Strength = player?.Str ?? 0,
                Dexterity = player?.Dex ?? 0,
                Intelligence = player?.Int ?? 0,
                Constitution = player?.Con ?? 0,
                Bag = Enumerable.Range(1, 8)
                    .Select(slotNumber => BuildSlotViewModel(slotNumber, rows.GetValueOrDefault(slotNumber)))
                    .ToList(),
                WeaponSlot = player?.EquippedWeaponId is { Length: > 0 } weaponId
                    ? BuildSlotViewModel(0, new Inventories { UserId = userId, ItemId = weaponId, IsWeapon = true })
                    : null,
                ArmorSlot = player?.EquippedArmorId is { Length: > 0 } armorId
                    ? BuildSlotViewModel(0, new Inventories { UserId = userId, ItemId = armorId, IsArmor = true })
                    : null
            };

            return PartialView("_InventoryPanel", model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UseConsumable(int slotNumber)
        {
            var userId = GetCurrentUserId();
            bool used = !string.IsNullOrEmpty(userId) && _inventoryService.UseConsumable(userId, slotNumber);
            if (!used)
                return MutationResult(false, "Item used.", "Could not use that item.");

            var player = _context.Player.FirstOrDefault(candidate => candidate.UserId == userId);
            if (player is null)
                return StatusCode(500, new { success = false, message = "The item was used, but player stats could not be refreshed." });

            return Json(new
            {
                success = true,
                message = "Item used.",
                player = new
                {
                    currentHp = player.CurrentHp,
                    maxHp = player.MaxHp,
                    strength = player.Str,
                    dexterity = player.Dex,
                    intelligence = player.Int,
                    constitution = player.Con
                }
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Move(string? source, string? destination)
        {
            var userId = GetCurrentUserId();
            bool moved = !string.IsNullOrEmpty(userId)
                && !string.IsNullOrWhiteSpace(source)
                && !string.IsNullOrWhiteSpace(destination)
                && _inventoryService.MoveItem(userId, source, destination);
            return MutationResult(moved, "Item moved.", "That item cannot be moved to the selected slot.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EquipWeapon(string weaponId)
        {
            var userId = GetCurrentUserId();
            bool equipped = !string.IsNullOrEmpty(userId) && _inventoryService.EquipWeapon(userId, weaponId);
            return MutationResult(equipped, "Weapon equipped.", "Could not equip that weapon.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UnequipWeapon()
        {
            var userId = GetCurrentUserId();
            bool unequipped = !string.IsNullOrEmpty(userId) && _inventoryService.UnequipWeapon(userId);
            return MutationResult(unequipped, "Weapon unequipped to backpack.", "Could not unequip weapon. The backpack may be full.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EquipArmor(string armorId)
        {
            var userId = GetCurrentUserId();
            bool equipped = !string.IsNullOrEmpty(userId) && _inventoryService.EquipArmor(userId, armorId);
            return MutationResult(equipped, "Armor equipped.", "Could not equip that armor.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UnequipArmor()
        {
            var userId = GetCurrentUserId();
            bool unequipped = !string.IsNullOrEmpty(userId) && _inventoryService.UnequipArmor(userId);
            return MutationResult(unequipped, "Armor unequipped to backpack.", "Could not unequip armor. The backpack may be full.");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveItem(int slotNumber)
        {
            var userId = GetCurrentUserId();
            if (string.IsNullOrEmpty(userId) || slotNumber < 1 || slotNumber > 8)
                return MutationResult(false, "Item removed.", "That backpack slot is not valid.");

            var slot = _context.Inventory.FirstOrDefault(item => item.UserId == userId && item.SlotNumber == slotNumber);
            if (slot == null)
                return MutationResult(false, "Item removed.", "That slot is already empty.");

            _context.Inventory.Remove(slot);
            _context.SaveChanges();
            return MutationResult(true, "Item removed.", "Could not remove that item.");
        }

        private IActionResult MutationResult(bool succeeded, string successMessage, string failureMessage) =>
            succeeded
                ? Json(new { success = true, message = successMessage })
                : BadRequest(new { success = false, message = failureMessage });

        private InventorySlotViewModel BuildSlotViewModel(int slotNumber, Inventories? inv)
        {
            if (inv == null)
                return new InventorySlotViewModel { SlotNumber = slotNumber, IsEmpty = true };

            string itemName = inv.ItemId;
            string itemType = "Item";
            string? description = null;

            if (inv.IsConsumable)
            {
                var consumable = _context.Consumable.FirstOrDefault(item => item.Id == inv.ItemId);
                itemName = consumable?.Name ?? inv.ItemId;
                itemType = itemName.Contains("tome", StringComparison.OrdinalIgnoreCase)
                    || itemName.Contains("manual", StringComparison.OrdinalIgnoreCase)
                    ? "Tome"
                    : consumable?.HealAmount > 0 && itemName.Contains("potion", StringComparison.OrdinalIgnoreCase)
                        ? "Potion"
                        : "Supply";
                if (consumable != null)
                {
                    var effects = new List<string>();
                    if (consumable.HealAmount != 0) effects.Add($"Heal: +{consumable.HealAmount} HP");
                    if (consumable.StrBuff != 0) effects.Add($"STR: +{consumable.StrBuff}");
                    if (consumable.DexBuff != 0) effects.Add($"DEX: +{consumable.DexBuff}");
                    if (consumable.IntBuff != 0) effects.Add($"INT: +{consumable.IntBuff}");
                    if (consumable.ConBuff != 0) effects.Add($"CON: +{consumable.ConBuff}");
                    description = effects.Count > 0 ? string.Join(" | ", effects) : "No effect";
                }
            }
            else if (inv.IsWeapon)
            {
                itemType = "Weapon";
                var weapon = _context.Weapon.FirstOrDefault(item => item.Id == inv.ItemId);
                itemName = weapon?.Name ?? inv.ItemId;
                if (weapon != null)
                    description = $"ATK: {weapon.BaseAtkDmg:0.#} | SPD: {weapon.BaseAtkSpd:0.##}";
            }
            else if (inv.IsArmor)
            {
                itemType = "Armor";
                var armor = _context.Armor.FirstOrDefault(item => item.Id == inv.ItemId);
                itemName = armor?.Name ?? inv.ItemId;
                if (armor != null)
                    description = $"DEF: {armor.BaseDef:0.#} | HP: +{armor.BaseHpAdd:0.#}";
            }

            return new InventorySlotViewModel
            {
                SlotNumber = slotNumber,
                IsEmpty = false,
                ItemId = inv.ItemId,
                ItemName = itemName,
                ItemType = itemType,
                IsWeapon = inv.IsWeapon,
                IsArmor = inv.IsArmor,
                IsConsumable = inv.IsConsumable,
                Description = description,
                ImagePath = GetImagePath(itemName, inv)
            };
        }

        private static string? GetImagePath(string itemName, Inventories item)
        {
            if (item.IsWeapon)
            {
                return itemName switch
                {
                    "Rusty Sword" => "/images/Weapons/RUSTED-SWORD.png",
                    "Wooden Club" => "/images/Weapons/WOODEN-CLUB.png",
                    "Apprentice Staff" => "/images/Weapons/APPRENTICE-STAFF.png",
                    "Long Bow" => "/images/Weapons/BOW.png",
                    "Battle Axe" => "/images/Weapons/BATTLE-AXE.png",
                    "Iron Dagger" => "/images/Weapons/DAGGER.png",
                    "Magical Sword" => "/images/Weapons/MAGICAL-SWORD.png",
                    _ => null
                };
            }

            if (item.IsArmor)
            {
                return itemName switch
                {
                    "Cloth Tunic" => "/images/Armor/Cloth Tunic.png",
                    "Leather Vest" => "/images/Armor/Leather Vest.png",
                    "Iron Plate" => "/images/Armor/Iron Plate.png",
                    _ => null
                };
            }

            return itemName switch
            {
                "Small Health Potion" => "/images/Inventory/Health Potion.png",
                "Greater Health Potion" => "/images/Inventory/Greater Health Potion.png",
                "Tome of Strength" => "/images/Inventory/Tome of Strength.png",
                "Manual of Quickness" => "/images/Inventory/Manual of Quickness.png",
                "Manual of Bodily Health" => "/images/Inventory/Manual of Bodily Health.png",
                "Tome of Clear Thought" => "/images/Inventory/Tome of Clear Thought.png",
                "Traveler's Rations" => "/images/Inventory/Traveler's Rations.png",
                "Roasted Venison" => "/images/Inventory/Roasted Venison Hearty.png",
                "Hearty Tavern Stew" => "/images/Inventory/Tavern Stew.png",
                _ => null
            };
        }
    }
}