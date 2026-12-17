using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.BaseModels
{
    public class Inventories
    {
        public string UserId { get; set; } = string.Empty;

        [Range(1, 8)]
        public int SlotNumber { get; set; } // 1 to 8

        public string ItemId { get; set; }
        public bool IsWeapon { get; set; }
        public bool IsArmor { get; set; }
        public bool IsConsumable { get; set; }
        public bool IsRandomItem { get; set; }
    }
}