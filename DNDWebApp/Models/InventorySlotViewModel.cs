namespace DNDWebApp.Models.ViewModels
{
    public class InventorySlotViewModel
    {
        public int SlotNumber { get; set; }
        public bool IsEmpty { get; set; }
        public string? ItemId { get; set; }
        public string? ItemName { get; set; }
        public string? ItemType { get; set; } // "Weapon", "Armor", "Consumable", "Random"
        public bool IsWeapon { get; set; }
        public bool IsArmor { get; set; }
        public bool IsConsumable { get; set; }
        public string? Description { get; set; }
    }
}