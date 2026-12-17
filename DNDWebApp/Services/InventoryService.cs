using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Services
{
    public class InventoryService
    {
        private readonly DnDContext _context;

        public InventoryService(DnDContext context)
        {
            _context = context;
        }

        // EQUIP / UNEQUIP
        public void EquipWeapon(string playerId, string weaponId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            var weapon = _context.Weapon.FirstOrDefault(w => w.Id == weaponId);

            if (player != null && weapon != null)
            {
                player.EquippedWeaponId = weaponId;
                _context.SaveChanges();
            }
        }

        public void UnequipWeapon(string playerId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);

            if (player != null && player.EquippedWeaponId != null)
            {
                player.EquippedWeaponId = null;
                _context.SaveChanges();
            }
        }

        public void EquipArmor(string playerId, string armorId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            var armor = _context.Armor.FirstOrDefault(a => a.Id == armorId);

            if (player != null && armor != null)
            {
                player.EquippedArmorId = armorId;
                _context.SaveChanges();
            }
        }

        public void UnequipArmor(string playerId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);

            if (player != null && player.EquippedArmorId != null)
            {
                player.EquippedArmorId = null;
                _context.SaveChanges();
            }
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