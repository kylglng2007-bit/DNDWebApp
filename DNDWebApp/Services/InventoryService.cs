using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Services
{
    public class InventoryService
    {

        private readonly DnDContext? _context;

        public InventoryService()
        {
        }

        public InventoryService(DnDContext context)
        {
            _context = context;
        }

        public void EquipWeapon(int playerId, string weaponId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            var weapon = _context.Weapon.FirstOrDefault(w => w.Id == weaponId);

            if (player != null && weapon != null)
            {
                player.EquippedWeaponId = weaponId;
                _context.SaveChanges();
            }
        }
        public void UnequipWeapon(int playerId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);

            if (player.EquippedWeaponId != null)
            {
                player.EquippedWeaponId = null;
                _context.SaveChanges();
            }
        }

        public void EquipArmor(int playerId, string armorId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);
            var armor = _context.Armor.FirstOrDefault(w => w.Id == armorId);

            if (player != null && armor != null)
            {
                player.EquippedWeaponId = armorId;
                _context.SaveChanges();
            }
        }

        public void UnequipArmor(int playerId)
        {
            var player = _context.Player.FirstOrDefault(p => p.UserId == playerId);

            if (player.EquippedArmorId != null)
            {
                player.EquippedWeaponId = null;
                _context.SaveChanges();
            }
        }

    }
}
