using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace DNDWebApp.Tests;

[TestFixture]
public class InventoryServiceTests
{
    private const string PlayerId = "test-player";
    private DnDContext _context = null!;
    private InventoryService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<DnDContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new DnDContext(options);
        _service = new InventoryService(_context);
        _context.Player.Add(new Players { UserId = PlayerId });
        _context.SaveChanges();
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public void AddToInventory_UsesFirstFreeBackpackSlot()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "existing", isRandomItem: true));
        _context.SaveChanges();

        bool result = _service.AddToInventory(PlayerId, "potion", isConsumable: true);

        Assert.That(result, Is.True);
        var added = _context.Inventory.Single(item => item.ItemId == "potion");
        Assert.That(added.SlotNumber, Is.EqualTo(2));
        Assert.That(added.IsConsumable, Is.True);
    }

    [Test]
    public void AddToInventory_ReturnsFalseForUnknownPlayer()
    {
        bool result = _service.AddToInventory("missing-player", "potion");

        Assert.That(result, Is.False);
        Assert.That(_context.Inventory, Is.Empty);
    }

    [Test]
    public void AddToInventory_ReturnsFalseWhenBackpackIsFull()
    {
        for (int slot = 1; slot <= 8; slot++)
            _context.Inventory.Add(CreateInventoryItem(slot, $"item-{slot}"));
        _context.SaveChanges();

        bool result = _service.AddToInventory(PlayerId, "extra-item");

        Assert.That(result, Is.False);
        Assert.That(_context.Inventory.Count(), Is.EqualTo(8));
    }

    [Test]
    public void UseConsumable_AppliesBuffsClampsHpAndRemovesItem()
    {
        var player = _context.Player.Single();
        player.CurrentHp = 3;
        _context.Consumable.Add(new Consumables
        {
            Id = "stew",
            Name = "Hearty Tavern Stew",
            HealAmount = 5,
            StrBuff = 1,
            DexBuff = 2,
            IntBuff = 3,
            ConBuff = 4
        });
        _context.Inventory.Add(CreateInventoryItem(2, "stew", isConsumable: true));
        _context.SaveChanges();

        bool result = _service.UseConsumable(PlayerId, 2);

        Assert.That(result, Is.True);
        Assert.That(player.CurrentHp, Is.EqualTo(player.MaxHp));
        Assert.That(player.Str, Is.EqualTo(5));
        Assert.That(player.Dex, Is.EqualTo(6));
        Assert.That(player.Int, Is.EqualTo(7));
        Assert.That(player.Con, Is.EqualTo(8));
        Assert.That(_context.Inventory, Is.Empty);
    }

    [Test]
    public void UseConsumable_ReturnsFalseWhenSlotIsNotConsumable()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "weapon", isWeapon: true));
        _context.SaveChanges();

        bool result = _service.UseConsumable(PlayerId, 1);

        Assert.That(result, Is.False);
        Assert.That(_context.Inventory.Count(), Is.EqualTo(1));
    }

    [Test]
    public void UseConsumable_ReturnsFalseWhenConsumableDefinitionIsMissing()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "missing-consumable", isConsumable: true));
        _context.SaveChanges();

        bool result = _service.UseConsumable(PlayerId, 1);

        Assert.That(result, Is.False);
        Assert.That(_context.Inventory.Count(), Is.EqualTo(1));
    }

    [Test]
    public void EquipWeapon_EquipsWeaponAndRemovesItFromBackpack()
    {
        AddWeapon("sword");
        _context.Inventory.Add(CreateInventoryItem(1, "sword", isWeapon: true));
        _context.SaveChanges();

        bool result = _service.EquipWeapon(PlayerId, "sword");

        Assert.That(result, Is.True);
        Assert.That(_context.Player.Single().EquippedWeaponId, Is.EqualTo("sword"));
        Assert.That(_context.Inventory, Is.Empty);
    }

    [Test]
    public void EquipWeapon_ReplacesCurrentlyEquippedWeaponInBackpackSlot()
    {
        var player = _context.Player.Single();
        player.EquippedWeaponId = "old-sword";
        AddWeapon("new-sword");
        _context.Inventory.Add(CreateInventoryItem(3, "new-sword", isWeapon: true));
        _context.SaveChanges();

        bool result = _service.EquipWeapon(PlayerId, "new-sword");

        Assert.That(result, Is.True);
        Assert.That(player.EquippedWeaponId, Is.EqualTo("new-sword"));
        var returnedWeapon = _context.Inventory.Single();
        Assert.That(returnedWeapon.SlotNumber, Is.EqualTo(3));
        Assert.That(returnedWeapon.ItemId, Is.EqualTo("old-sword"));
        Assert.That(returnedWeapon.IsWeapon, Is.True);
    }

    [Test]
    public void EquipArmor_EquipsArmorAndRemovesItFromBackpack()
    {
        AddArmor("leather");
        _context.Inventory.Add(CreateInventoryItem(1, "leather", isArmor: true));
        _context.SaveChanges();

        bool result = _service.EquipArmor(PlayerId, "leather");

        Assert.That(result, Is.True);
        Assert.That(_context.Player.Single().EquippedArmorId, Is.EqualTo("leather"));
        Assert.That(_context.Inventory, Is.Empty);
    }

    [Test]
    public void EquipWeapon_ReturnsFalseWhenWeaponIsNotOwnedInBackpack()
    {
        AddWeapon("sword");
        _context.SaveChanges();

        bool result = _service.EquipWeapon(PlayerId, "sword");

        Assert.That(result, Is.False);
        Assert.That(_context.Player.Single().EquippedWeaponId, Is.Null);
    }

    [Test]
    public void UnequipWeapon_MovesItToFirstFreeSlot()
    {
        var player = _context.Player.Single();
        player.EquippedWeaponId = "sword";
        _context.Inventory.Add(CreateInventoryItem(1, "existing"));
        _context.SaveChanges();

        bool result = _service.UnequipWeapon(PlayerId);

        Assert.That(result, Is.True);
        Assert.That(player.EquippedWeaponId, Is.Null);
        var unequipped = _context.Inventory.Single(item => item.ItemId == "sword");
        Assert.That(unequipped.SlotNumber, Is.EqualTo(2));
        Assert.That(unequipped.IsWeapon, Is.True);
    }

    [Test]
    public void UnequipArmor_ReturnsFalseWhenBackpackIsFull()
    {
        var player = _context.Player.Single();
        player.EquippedArmorId = "leather";
        for (int slot = 1; slot <= 8; slot++)
            _context.Inventory.Add(CreateInventoryItem(slot, $"item-{slot}"));
        _context.SaveChanges();

        bool result = _service.UnequipArmor(PlayerId);

        Assert.That(result, Is.False);
        Assert.That(player.EquippedArmorId, Is.EqualTo("leather"));
        Assert.That(_context.Inventory.Count(), Is.EqualTo(8));
    }

    [Test]
    public void MoveItem_MovesBackpackItemToEmptySlot()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "potion", isConsumable: true));
        _context.SaveChanges();

        bool result = _service.MoveItem(PlayerId, "bag:1", "bag:4");

        Assert.That(result, Is.True);
        var moved = _context.Inventory.Single();
        Assert.That(moved.SlotNumber, Is.EqualTo(4));
        Assert.That(moved.ItemId, Is.EqualTo("potion"));
        Assert.That(moved.IsConsumable, Is.True);
    }

    [Test]
    public void MoveItem_SwapsTwoOccupiedBackpackSlots()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "potion", isConsumable: true));
        _context.Inventory.Add(CreateInventoryItem(2, "sword", isWeapon: true));
        _context.SaveChanges();

        bool result = _service.MoveItem(PlayerId, "bag:1", "bag:2");

        Assert.That(result, Is.True);
        Assert.That(_context.Inventory.Single(item => item.SlotNumber == 1).ItemId, Is.EqualTo("sword"));
        Assert.That(_context.Inventory.Single(item => item.SlotNumber == 1).IsWeapon, Is.True);
        Assert.That(_context.Inventory.Single(item => item.SlotNumber == 2).ItemId, Is.EqualTo("potion"));
        Assert.That(_context.Inventory.Single(item => item.SlotNumber == 2).IsConsumable, Is.True);
    }

    [Test]
    public void MoveItem_MovesWeaponToEquipmentAndReturnsOldWeaponToBagSlot()
    {
        var player = _context.Player.Single();
        player.EquippedWeaponId = "old-sword";
        AddWeapon("new-sword");
        _context.Inventory.Add(CreateInventoryItem(3, "new-sword", isWeapon: true));
        _context.SaveChanges();

        bool result = _service.MoveItem(PlayerId, "bag:3", "weapon");

        Assert.That(result, Is.True);
        Assert.That(player.EquippedWeaponId, Is.EqualTo("new-sword"));
        var oldWeapon = _context.Inventory.Single();
        Assert.That(oldWeapon.SlotNumber, Is.EqualTo(3));
        Assert.That(oldWeapon.ItemId, Is.EqualTo("old-sword"));
    }

    [Test]
    public void MoveItem_RejectsMovingConsumableToEquipmentSlot()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "potion", isConsumable: true));
        _context.SaveChanges();

        bool result = _service.MoveItem(PlayerId, "bag:1", "weapon");

        Assert.That(result, Is.False);
        Assert.That(_context.Inventory.Single().ItemId, Is.EqualTo("potion"));
        Assert.That(_context.Player.Single().EquippedWeaponId, Is.Null);
    }

    [Test]
    public void MoveItem_MovesEquippedWeaponToEmptyBackpackSlot()
    {
        var player = _context.Player.Single();
        player.EquippedWeaponId = "sword";
        AddWeapon("sword");
        _context.SaveChanges();

        bool result = _service.MoveItem(PlayerId, "weapon", "bag:5");

        Assert.That(result, Is.True);
        Assert.That(player.EquippedWeaponId, Is.Null);
        var moved = _context.Inventory.Single();
        Assert.That(moved.SlotNumber, Is.EqualTo(5));
        Assert.That(moved.ItemId, Is.EqualTo("sword"));
        Assert.That(moved.IsWeapon, Is.True);
    }

    [Test]
    public void MoveItem_RejectsInvalidSlotAndMissingPlayer()
    {
        _context.Inventory.Add(CreateInventoryItem(1, "potion"));
        _context.SaveChanges();

        Assert.That(_service.MoveItem(PlayerId, "bag:1", "bag:9"), Is.False);
        Assert.That(_service.MoveItem("missing-player", "bag:1", "bag:2"), Is.False);
        Assert.That(_context.Inventory.Single().ItemId, Is.EqualTo("potion"));
    }

    private void AddWeapon(string id) =>
        _context.Weapon.Add(new Weapons { Id = id, Name = id, Tier = "Test" });

    private void AddArmor(string id) =>
        _context.Armor.Add(new Armors { Id = id, Name = id, Tier = "Test" });

    private static Inventories CreateInventoryItem(
        int slot,
        string itemId,
        bool isWeapon = false,
        bool isArmor = false,
        bool isConsumable = false,
        bool isRandomItem = false) =>
        new()
        {
            UserId = PlayerId,
            SlotNumber = slot,
            ItemId = itemId,
            IsWeapon = isWeapon,
            IsArmor = isArmor,
            IsConsumable = isConsumable,
            IsRandomItem = isRandomItem
        };
}
