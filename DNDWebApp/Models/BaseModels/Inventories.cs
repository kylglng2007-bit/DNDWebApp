using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.BaseModels
{
    public class Inventories
    {
        [Key]
        public int UserId { get; set; }

        [Range(1, 8)]
        public int SlotNumber { get; set; } // 1 to 8

        public string? WeaponId { get; set; }
        public string? ArmorId { get; set; }
        public string? ConsumableId { get; set; }
        public string? RandomItemId { get; set; }
    }
}