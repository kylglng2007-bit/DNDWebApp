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
        public string? ImagePath { get; set; }
    }

    public sealed class InventoryPanelViewModel
    {
        public bool PlayerExists { get; set; }
        public string? PlayerName { get; set; }
        public int Gold { get; set; }
        public int CurrentHp { get; set; }
        public int MaxHp { get; set; }
        public int Strength { get; set; }
        public int Dexterity { get; set; }
        public int Intelligence { get; set; }
        public int Constitution { get; set; }
        public List<InventorySlotViewModel> Bag { get; set; } = [];
        public InventorySlotViewModel? WeaponSlot { get; set; }
        public InventorySlotViewModel? ArmorSlot { get; set; }
    }
}
