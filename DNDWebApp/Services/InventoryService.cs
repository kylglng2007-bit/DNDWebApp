using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Services
{
    public class InventoryService
    {
        private const int MaxBackpackSlot = 8;
        private const int WeaponSlotNumber = 9;
        private const int ArmorSlotNumber = 10;

        private readonly DnDContext _context;

        public InventoryService(DnDContext context)
        {
            _context = context;
        }

        // EQUIP / UNEQUIP (Slots 9 = Weapon, 10 = Armor; Backpack = 1..8)
        public bool EquipWeapon(string playerId, string weaponId)
        {
            return EquipItemToSlot(playerId, weaponId, WeaponSlotNumber, isWeapon: true);
        }

        public bool UnequipWeapon(string playerId)
        {
            return UnequipItemFromSlot(playerId, WeaponSlotNumber, isWeapon: true);
        }

        public bool EquipArmor(string playerId, string armorId)
        {
            return EquipItemToSlot(playerId, armorId, ArmorSlotNumber, isWeapon: false);
        }

        public bool UnequipArmor(string playerId)
        {
            return UnequipItemFromSlot(playerId, ArmorSlotNumber, isWeapon: false);
        }

        private bool EquipItemToSlot(string playerId, string itemId, int targetSlot, bool isWeapon)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            if (player == null)
                return false;

            bool itemExists = isWeapon
                ? _context.Weapon.Any(w => w.Id == itemId)
                : _context.Armor.Any(a => a.Id == itemId);

            if (!itemExists)
                return false;

            var bagItem = _context.Inventory.FirstOrDefault(i =>
                i.UserId == playerId &&
                i.ItemId == itemId &&
                i.SlotNumber >= 1 &&
                i.SlotNumber <= MaxBackpackSlot &&
                (isWeapon ? i.IsWeapon : i.IsArmor));

            if (bagItem == null)
                return false;

            int freedBagSlot = bagItem.SlotNumber;

            var currentlyEquipped = _context.Inventory.FirstOrDefault(i =>
                i.UserId == playerId &&
                i.SlotNumber == targetSlot);

            int? swapDestinationSlot = currentlyEquipped != null
                ? (GetNextFreeBackpackSlot(playerId, excludeSlot: freedBagSlot) ?? freedBagSlot)
                : null;

            _context.Inventory.Remove(bagItem);
            if (currentlyEquipped != null)
                _context.Inventory.Remove(currentlyEquipped);

            _context.SaveChanges();

            _context.Inventory.Add(new Inventories
            {
                UserId = playerId,
                SlotNumber = targetSlot,
                ItemId = bagItem.ItemId,
                IsWeapon = bagItem.IsWeapon,
                IsArmor = bagItem.IsArmor,
                IsConsumable = bagItem.IsConsumable,
                IsRandomItem = bagItem.IsRandomItem
            });

            if (currentlyEquipped != null && swapDestinationSlot.HasValue)
            {
                _context.Inventory.Add(new Inventories
                {
                    UserId = playerId,
                    SlotNumber = swapDestinationSlot.Value,
                    ItemId = currentlyEquipped.ItemId,
                    IsWeapon = currentlyEquipped.IsWeapon,
                    IsArmor = currentlyEquipped.IsArmor,
                    IsConsumable = currentlyEquipped.IsConsumable,
                    IsRandomItem = currentlyEquipped.IsRandomItem
                });
            }

            if (isWeapon)
                player.EquippedWeaponId = itemId;
            else
                player.EquippedArmorId = itemId;

            _context.SaveChanges();
            return true;
        }

        private bool UnequipItemFromSlot(string playerId, int targetSlot, bool isWeapon)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            if (player == null)
                return false;

            var equippedItem = _context.Inventory.FirstOrDefault(i =>
                i.UserId == playerId &&
                i.SlotNumber == targetSlot);

            if (equippedItem == null)
                return false;

            int? freeBagSlot = GetNextFreeBackpackSlot(playerId);
            if (freeBagSlot == null)
                return false;

            var movedItem = new Inventories
            {
                UserId = playerId,
                SlotNumber = freeBagSlot.Value,
                ItemId = equippedItem.ItemId,
                IsWeapon = equippedItem.IsWeapon,
                IsArmor = equippedItem.IsArmor,
                IsConsumable = equippedItem.IsConsumable,
                IsRandomItem = equippedItem.IsRandomItem
            };

            _context.Inventory.Remove(equippedItem);
            _context.Inventory.Add(movedItem);

            if (isWeapon)
                player.EquippedWeaponId = null;
            else
                player.EquippedArmorId = null;

            _context.SaveChanges();
            return true;
        }

        private int? GetNextFreeBackpackSlot(string playerId, int? excludeSlot = null)
        {
            var usedSlots = _context.Inventory
                .Where(i => i.UserId == playerId && i.SlotNumber >= 1 && i.SlotNumber <= MaxBackpackSlot)
                .Select(i => i.SlotNumber)
                .ToHashSet();

            for (int slot = 1; slot <= MaxBackpackSlot; slot++)
            {
                if (slot == excludeSlot)
                    continue;

                if (!usedSlots.Contains(slot))
                    return slot;
            }

            return null;
        }

        // USE CONSUMABLE FROM A SPECIFIC SLOT (1..8)
        public bool UseConsumable(string playerId, int slotNumber, int maxHp)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            var slot = _context.Inventory.FirstOrDefault(i => i.UserId == playerId && i.SlotNumber == slotNumber);

            if (player == null || slot == null || !slot.IsConsumable)
                return false;

            var consumable = _context.Consumable.FirstOrDefault(c => c.Id == slot.ItemId);

            if (consumable == null)
                return false;

            player.Con += consumable.ConBuff;
            player.Dex += consumable.DexBuff;
            player.Str += consumable.StrBuff;
            player.Int += consumable.IntBuff;
            player.CurrentHp = Math.Clamp(player.CurrentHp + consumable.HealAmount, 0, maxHp);

            _context.Inventory.Remove(slot);
            _context.SaveChanges();
            return true;
        }

        // ADD ITEM TO FIRST OPEN SLOT (1..8)
        public bool AddToInventory(
            string playerId,
            string itemId,
            bool isWeapon = false,
            bool isArmor = false,
            bool isConsumable = false,
            bool isRandomItem = false)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            if (player == null)
                return false;

            var usedSlots = _context.Inventory
                .Where(i => i.UserId == playerId)
                .Select(i => i.SlotNumber)
                .ToList();

            int openSlot = Enumerable.Range(1, 8).FirstOrDefault(s => !usedSlots.Contains(s));
            if (openSlot == 0)
                return false;

            _context.Inventory.Add(new Inventories
            {
                UserId = playerId,
                SlotNumber = openSlot,
                ItemId = itemId,
                IsWeapon = isWeapon,
                IsArmor = isArmor,
                IsConsumable = isConsumable,
                IsRandomItem = isRandomItem
            });

            _context.SaveChanges();
            return true;
        }
    }
}