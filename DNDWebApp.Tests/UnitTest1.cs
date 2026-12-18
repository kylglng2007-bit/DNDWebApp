using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace DNDWebApp.Tests;

[TestFixture]
public class CombatServiceTests
{
    private DnDContext _context = null!;
    private CombatService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<DnDContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new DnDContext(options);
        _service = new CombatService(_context, new StatScalingService(_context));
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [TestCase(100, 25, 75)]
    [TestCase(10, 25, 0)]
    [TestCase(50, 0, 50)]
    [TestCase(50, -5, 50)]
    public void TakeDamage_UpdatesHpWithoutGoingBelowZero(
        double startingHp, double damage, double expectedHp)
    {
        var target = CreateCombatant(startingHp);

        _service.TakeDamage(target, damage);

        Assert.That(target.CurrentCombatHp, Is.EqualTo(expectedHp));
    }

    [Test]
    public void ScheduleNextAttack_AddsCooldownAndRoundsToThreeDecimals()
    {
        var fighter = CreateCombatant(100, attackSpeed: 2);

        _service.ScheduleNextAttack(fighter, currentTime: 1.234);

        Assert.That(fighter.NextAttackTime, Is.EqualTo(1.734).Within(0.0001));
    }

    private static Combatant CreateCombatant(double hp, double attackSpeed = 1) =>
        new(
            name: "Test fighter",
            isPlayer: true,
            maxCombatHp: hp,
            attackPower: 10,
            defense: 0,
            str: 0,
            dex: 0,
            intel: 0,
            con: 0,
            evasionRate: 0,
            attackSpeed: attackSpeed,
            critRate: 0);
}