using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace DNDWebApp.Tests;

[TestFixture]
public class StatScalingServiceTests
{
    private DnDContext _context = null!;
    private StatScalingService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<DnDContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new DnDContext(options);
        _service = new StatScalingService(_context);
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public void CalculateArmorHp_NullArmor_DoesNotChangeCombatant()
    {
        var combatant = CreateCombatant();

        _service.CalculateArmorHp(null, combatant);

        Assert.That(combatant.MaxCombatHp, Is.EqualTo(100));
        Assert.That(combatant.Defense, Is.EqualTo(5));
        Assert.That(combatant.EvasionRate, Is.EqualTo(0.1));
        Assert.That(combatant.AttackPower, Is.EqualTo(10));
    }

    [Test]
    public void CalculateArmorHp_AppliesBaseHpAndStrengthScaling()
    {
        var combatant = CreateCombatant();
        var armor = new Armors { BaseHpAdd = 10, IsStrMult = true };

        _service.CalculateArmorHp(armor, combatant);

        Assert.That(combatant.MaxCombatHp, Is.EqualTo(111));
        Assert.That(combatant.Defense, Is.EqualTo(9));
    }

    [Test]
    public void CalculateArmorHp_AppliesDexterityIntelligenceAndConstitutionScaling()
    {
        var combatant = CreateCombatant();
        var armor = new Armors
        {
            BaseHpAdd = 10,
            IsDexMult = true,
            IsIntMult = true,
            IsConMult = true
        };

        _service.CalculateArmorHp(armor, combatant);

        Assert.That(combatant.MaxCombatHp, Is.EqualTo(117));
        Assert.That(combatant.EvasionRate, Is.EqualTo(0.14).Within(0.0001));
        Assert.That(combatant.AttackPower, Is.EqualTo(10.2).Within(0.0001));
    }

    [Test]
    public void CalculateArmorHp_DualScalingUsesLowerRate()
    {
        var combatant = CreateCombatant();
        var armor = new Armors
        {
            BaseHpAdd = 10,
            IsDualScaled = true,
            IsConMult = true
        };

        _service.CalculateArmorHp(armor, combatant);

        Assert.That(combatant.MaxCombatHp, Is.EqualTo(114.4).Within(0.0001));
    }

    [Test]
    public void CalculateWeaponDmg_NullWeapon_DoesNotChangeCombatant()
    {
        var combatant = CreateCombatant();

        _service.CalculateWeaponDmg(null, combatant);

        Assert.That(combatant.AttackPower, Is.EqualTo(10));
        Assert.That(combatant.AttackSpeed, Is.EqualTo(1));
        Assert.That(combatant.CritRate, Is.EqualTo(0.15));
        Assert.That(combatant.Defense, Is.EqualTo(5));
    }

    [Test]
    public void CalculateWeaponDmg_AppliesBaseDamageAndStrengthScaling()
    {
        var combatant = CreateCombatant();
        var weapon = new Weapons
        {
            BaseAtkDmg = 10,
            BaseAtkSpd = 1.5,
            IsStrMult = true
        };

        _service.CalculateWeaponDmg(weapon, combatant);

        Assert.That(combatant.AttackPower, Is.EqualTo(21.4).Within(0.0001));
        Assert.That(combatant.AttackSpeed, Is.EqualTo(1.5));
    }

    [Test]
    public void CalculateWeaponDmg_AppliesDexterityIntelligenceAndConstitutionScaling()
    {
        var combatant = CreateCombatant();
        var weapon = new Weapons
        {
            BaseAtkDmg = 10,
            BaseAtkSpd = 1,
            IsDexMult = true,
            IsIntMult = true,
            IsConMult = true
        };

        _service.CalculateWeaponDmg(weapon, combatant);

        Assert.That(combatant.AttackPower, Is.EqualTo(23).Within(0.0001));
        Assert.That(combatant.AttackSpeed, Is.EqualTo(1.04).Within(0.0001));
        Assert.That(combatant.CritRate, Is.EqualTo(0.19).Within(0.0001));
        Assert.That(combatant.Defense, Is.EqualTo(9));
    }

    [Test]
    public void CalculateWeaponDmg_DualScalingUsesLowerRate()
    {
        var combatant = CreateCombatant();
        var weapon = new Weapons
        {
            BaseAtkDmg = 10,
            BaseAtkSpd = 1,
            IsDualScaled = true,
            IsStrMult = true
        };

        _service.CalculateWeaponDmg(weapon, combatant);

        Assert.That(combatant.AttackPower, Is.EqualTo(20.8).Within(0.0001));
    }

    private static Combatant CreateCombatant() =>
        new(
            name: "Test fighter",
            isPlayer: true,
            maxCombatHp: 100,
            attackPower: 10,
            defense: 5,
            str: 2,
            dex: 2,
            intel: 2,
            con: 2,
            evasionRate: 0.1,
            attackSpeed: 1,
            critRate: 0.15);
}
