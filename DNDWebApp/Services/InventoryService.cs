using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Services
{
    public class InventoryService
    {
        private const int MaxBackpackSlot = 8;

        private readonly DnDContext _context;

        public InventoryService(DnDContext context)
        {
            _context = context;
        }

        public bool EquipWeapon(string playerId, string weaponId) =>
            EquipItemToSlot(playerId, weaponId, isWeapon: true);

        public bool UnequipWeapon(string playerId) =>
            UnequipItemFromSlot(playerId, isWeapon: true);

        public bool EquipArmor(string playerId, string armorId) =>
            EquipItemToSlot(playerId, armorId, isWeapon: false);

        public bool UnequipArmor(string playerId) =>
            UnequipItemFromSlot(playerId, isWeapon: false);

        private bool EquipItemToSlot(string playerId, string itemId, bool isWeapon)
        {
            var player = _context.Player.FirstOrDefault(candidate => candidate.UserId == playerId);
            if (player == null)
                return false;

            bool itemExists = isWeapon
                ? _context.Weapon.Any(weapon => weapon.Id == itemId)
                : _context.Armor.Any(armor => armor.Id == itemId);
            if (!itemExists)
                return false;

            var bagItem = _context.Inventory.FirstOrDefault(item =>
                item.UserId == playerId
                && item.SlotNumber >= 1
                && item.SlotNumber <= MaxBackpackSlot
                && item.ItemId == itemId
                && (isWeapon ? item.IsWeapon : item.IsArmor));
            if (bagItem == null)
                return false;

            string? currentlyEquippedId = isWeapon ? player.EquippedWeaponId : player.EquippedArmorId;
            if (string.IsNullOrWhiteSpace(currentlyEquippedId))
            {
                _context.Inventory.Remove(bagItem);
            }
            else
            {
                bagItem.ItemId = currentlyEquippedId;
                bagItem.IsWeapon = isWeapon;
                bagItem.IsArmor = !isWeapon;
                bagItem.IsConsumable = false;
                bagItem.IsRandomItem = false;
            }

            if (isWeapon)
                player.EquippedWeaponId = itemId;
            else
                player.EquippedArmorId = itemId;

            _context.SaveChanges();
            return true;
        }

        private bool UnequipItemFromSlot(string playerId, bool isWeapon)
        {
            var player = _context.Player.FirstOrDefault(candidate => candidate.UserId == playerId);
            if (player == null)
                return false;

            string? equippedItemId = isWeapon ? player.EquippedWeaponId : player.EquippedArmorId;
            if (string.IsNullOrWhiteSpace(equippedItemId))
                return false;

            int? freeBagSlot = GetNextFreeBackpackSlot(playerId);
            if (freeBagSlot == null)
                return false;

            _context.Inventory.Add(new Inventories
            {
                UserId = playerId,
                SlotNumber = freeBagSlot.Value,
                ItemId = equippedItemId,
                IsWeapon = isWeapon,
                IsArmor = !isWeapon
            });

            if (isWeapon)
                player.EquippedWeaponId = null;
            else
                player.EquippedArmorId = null;

            _context.SaveChanges();
            return true;
        }

        private int? GetNextFreeBackpackSlot(string playerId)
        {
            var usedSlots = _context.Inventory
                .Where(i => i.UserId == playerId && i.SlotNumber >= 1 && i.SlotNumber <= MaxBackpackSlot)
                .Select(i => i.SlotNumber)
                .ToHashSet();

            for (int slot = 1; slot <= MaxBackpackSlot; slot++)
            {
                if (!usedSlots.Contains(slot))
                    return slot;
            }

            return null;
        }

        public bool MoveItem(string playerId, string source, string destination)
        {
            if (string.IsNullOrWhiteSpace(source) || string.IsNullOrWhiteSpace(destination))
                return false;

            var player = _context.Player.FirstOrDefault(candidate => candidate.UserId == playerId);
            if (player == null)
                return false;

            var sourceParts = source.Split(':', 2);
            var destinationParts = destination.Split(':', 2);
            if (sourceParts.Length == 0 || destinationParts.Length == 0)
                return false;

            if (sourceParts[0] == "bag")
            {
                if (sourceParts.Length != 2 || !int.TryParse(sourceParts[1], out var sourceSlot)
                    || sourceSlot < 1 || sourceSlot > MaxBackpackSlot)
                    return false;

                var sourceItem = _context.Inventory.FirstOrDefault(item => item.UserId == playerId && item.SlotNumber == sourceSlot);
                if (sourceItem == null)
                    return false;

                if (destinationParts[0] == "bag")
                {
                    if (destinationParts.Length != 2 || !int.TryParse(destinationParts[1], out var destinationSlot)
                        || destinationSlot < 1 || destinationSlot > MaxBackpackSlot || destinationSlot == sourceSlot)
                        return false;

                    var destinationItem = _context.Inventory.FirstOrDefault(item => item.UserId == playerId && item.SlotNumber == destinationSlot);
                    if (destinationItem == null)
                    {
                        _context.Inventory.Add(new Inventories
                        {
                            UserId = sourceItem.UserId,
                            SlotNumber = destinationSlot,
                            ItemId = sourceItem.ItemId,
                            IsWeapon = sourceItem.IsWeapon,
                            IsArmor = sourceItem.IsArmor,
                            IsConsumable = sourceItem.IsConsumable,
                            IsRandomItem = sourceItem.IsRandomItem
                        });
                        _context.Inventory.Remove(sourceItem);
                    }
                    else
                    {
                        SwapItemContents(sourceItem, destinationItem);
                    }

                    _context.SaveChanges();
                    return true;
                }

                bool isWeapon = destinationParts[0] == "weapon";
                bool isArmor = destinationParts[0] == "armor";
                if (destinationParts.Length != 1 || (!isWeapon && !isArmor)
                    || (isWeapon && !sourceItem.IsWeapon) || (isArmor && !sourceItem.IsArmor))
                    return false;

                string? currentEquipmentId = isWeapon ? player.EquippedWeaponId : player.EquippedArmorId;
                if (isWeapon && !_context.Weapon.Any(weapon => weapon.Id == sourceItem.ItemId)
                    || isArmor && !_context.Armor.Any(armor => armor.Id == sourceItem.ItemId))
                    return false;

                if (isWeapon)
                    player.EquippedWeaponId = sourceItem.ItemId;
                else
                    player.EquippedArmorId = sourceItem.ItemId;

                if (string.IsNullOrWhiteSpace(currentEquipmentId))
                {
                    _context.Inventory.Remove(sourceItem);
                }
                else
                {
                    sourceItem.ItemId = currentEquipmentId;
                    sourceItem.IsWeapon = isWeapon;
                    sourceItem.IsArmor = isArmor;
                    sourceItem.IsConsumable = false;
                    sourceItem.IsRandomItem = false;
                }

                _context.SaveChanges();
                return true;
            }

            bool sourceIsWeapon = sourceParts[0] == "weapon";
            bool sourceIsArmor = sourceParts[0] == "armor";
            if (sourceParts.Length != 1 || (!sourceIsWeapon && !sourceIsArmor)
                || destinationParts[0] != "bag" || destinationParts.Length != 2
                || !int.TryParse(destinationParts[1], out var bagSlot) || bagSlot < 1 || bagSlot > MaxBackpackSlot)
                return false;

            string? equippedId = sourceIsWeapon ? player.EquippedWeaponId : player.EquippedArmorId;
            bool equippedItemExists = sourceIsWeapon
                ? _context.Weapon.Any(weapon => weapon.Id == equippedId)
                : _context.Armor.Any(armor => armor.Id == equippedId);
            if (string.IsNullOrWhiteSpace(equippedId) || !equippedItemExists)
                return false;

            var targetItem = _context.Inventory.FirstOrDefault(item => item.UserId == playerId && item.SlotNumber == bagSlot);
            if (targetItem != null)
            {
                if (sourceIsWeapon && !targetItem.IsWeapon || sourceIsArmor && !targetItem.IsArmor)
                    return false;

                if (sourceIsWeapon)
                    player.EquippedWeaponId = targetItem.ItemId;
                else
                    player.EquippedArmorId = targetItem.ItemId;

                targetItem.ItemId = equippedId;
                targetItem.IsWeapon = sourceIsWeapon;
                targetItem.IsArmor = sourceIsArmor;
                targetItem.IsConsumable = false;
                targetItem.IsRandomItem = false;
            }
            else
            {
                _context.Inventory.Add(new Inventories
                {
                    UserId = playerId,
                    SlotNumber = bagSlot,
                    ItemId = equippedId,
                    IsWeapon = sourceIsWeapon,
                    IsArmor = sourceIsArmor
                });

                if (sourceIsWeapon)
                    player.EquippedWeaponId = null;
                else
                    player.EquippedArmorId = null;
            }

            _context.SaveChanges();
            return true;
        }

        private static void SwapItemContents(Inventories first, Inventories second)
        {
            (first.ItemId, second.ItemId) = (second.ItemId, first.ItemId);
            (first.IsWeapon, second.IsWeapon) = (second.IsWeapon, first.IsWeapon);
            (first.IsArmor, second.IsArmor) = (second.IsArmor, first.IsArmor);
            (first.IsConsumable, second.IsConsumable) = (second.IsConsumable, first.IsConsumable);
            (first.IsRandomItem, second.IsRandomItem) = (second.IsRandomItem, first.IsRandomItem);
        }

        // USE CONSUMABLE FROM A SPECIFIC SLOT (1..8)
        public bool UseConsumable(string playerId, int slotNumber)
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
            player.CurrentHp = Math.Clamp(player.CurrentHp + consumable.HealAmount, 0, player.MaxHp);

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