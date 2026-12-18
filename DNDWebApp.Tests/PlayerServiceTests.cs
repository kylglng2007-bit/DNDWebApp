using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;
using DNDWebApp.Services;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;

namespace DNDWebApp.Tests;

[TestFixture]
public class PlayerServiceTests
{
    private DnDContext _context = null!;
    private PlayerService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new DbContextOptionsBuilder<DnDContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        _context = new DnDContext(options);
        _service = new PlayerService(_context);
    }

    [TearDown]
    public void TearDown() => _context.Dispose();

    [Test]
    public async Task CreateDefaultPlayerAsync_CreatesPlayerWithExpectedDefaultsAndStats()
    {
        var player = await _service.CreateDefaultPlayerAsync("user-1", "Aria");

        Assert.That(player.UserId, Is.EqualTo("user-1"));
        Assert.That(player.Name, Is.EqualTo("Aria"));
        Assert.That(player.MaxHp, Is.EqualTo(5));
        Assert.That(player.CurrentHp, Is.EqualTo(5));
        Assert.That(player.Gold, Is.EqualTo(20));
        Assert.That(player.CombatPower, Is.EqualTo(120));
        Assert.That(player.AttackPower, Is.EqualTo(10));
        Assert.That(player.AttackSpeed, Is.EqualTo(1));
        Assert.That(player.CombatHp, Is.EqualTo(100));
        Assert.That(player.Defense, Is.EqualTo(10));
        Assert.That(player.EvasionRate, Is.EqualTo(0.10));
        Assert.That(player.CritRate, Is.EqualTo(0.20));

        Assert.That(player.Str, Is.GreaterThanOrEqualTo(4));
        Assert.That(player.Dex, Is.GreaterThanOrEqualTo(4));
        Assert.That(player.Int, Is.GreaterThanOrEqualTo(4));
        Assert.That(player.Con, Is.GreaterThanOrEqualTo(4));
        Assert.That(player.Str + player.Dex + player.Int + player.Con, Is.EqualTo(25));
        Assert.That(await _context.Player.CountAsync(), Is.EqualTo(1));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public async Task CreateDefaultPlayerAsync_UsesFallbackNameForBlankName(string? name)
    {
        var player = await _service.CreateDefaultPlayerAsync("user-2", name);

        Assert.That(player.Name, Is.EqualTo("Adventurer"));
    }

    [Test]
    public async Task CreateDefaultPlayerAsync_ReturnsExistingPlayerWithoutCreatingDuplicate()
    {
        var existing = new Players
        {
            UserId = "user-3",
            Name = "Existing Hero"
        };
        _context.Player.Add(existing);
        await _context.SaveChangesAsync();

        var result = await _service.CreateDefaultPlayerAsync("user-3", "New Name");

        Assert.That(result, Is.SameAs(existing));
        Assert.That(result.Name, Is.EqualTo("Existing Hero"));
        Assert.That(await _context.Player.CountAsync(), Is.EqualTo(1));
    }

    [Test]
    public async Task GetByUserIdAsync_ReturnsMatchingPlayerOrNull()
    {
        _context.Player.Add(new Players { UserId = "user-4", Name = "Find Me" });
        await _context.SaveChangesAsync();

        var found = await _service.GetByUserIdAsync("user-4");
        var missing = await _service.GetByUserIdAsync("unknown-user");

        Assert.That(found?.Name, Is.EqualTo("Find Me"));
        Assert.That(missing, Is.Null);
    }
}
