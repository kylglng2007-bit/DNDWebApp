using DNDWebApp.Models.BaseModels;
using DNDWebApp.Services;
using NUnit.Framework;

namespace DNDWebApp.Tests;

[TestFixture]
public class RngServiceTests
{
    private RngService _service = null!;

    [SetUp]
    public void SetUp()
    {
        _service = new RngService();
    }

    [TestCase(20)]
    [TestCase(6)]
    [TestCase(100)]
    public void RollDie_ReturnsValueWithinRequestedRange(int sides)
    {
        for (int i = 0; i < 100; i++)
        {
            int result = _service.RollDie(sides);

            Assert.That(result, Is.InRange(1, sides));
        }
    }

    [TestCase(1, 0.15)]
    [TestCase(5, 0.75)]
    [TestCase(9, 0.95)]
    [TestCase(10, 1.00)]
    [TestCase(15, 1.50)]
    [TestCase(19, 1.90)]
    [TestCase(20, 2.50)]
    public void GetCombatMultiplier_UsesRollBoundaryAndScale(int roll, double expected)
    {
        double result = _service.GetCombatMultiplier(roll);

        Assert.That(result, Is.EqualTo(expected).Within(0.0001));
    }

    [TestCase(0, 0, 10, 5)]
    [TestCase(5, 40, 2, 40)]
    [TestCase(100, 100, 1, 95)]
    [TestCase(0, 40, 1, 35)]
    public void GetSuccessChance_ReturnsExpectedClampedValue(
        int statValue,
        int baseChance,
        int difficulty,
        int expected)
    {
        int result = _service.GetSuccessChance(statValue, baseChance, difficulty);

        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("str", 8)]
    [TestCase("dex", 7)]
    [TestCase("int", 6)]
    [TestCase("con", 5)]
    public void RollChoiceCheck_UsesNamedStatAndReturnsValidRange(
        string statName,
        int statValue)
    {
        var player = new Players();

        if (statName == "str") player.Str = statValue;
        if (statName == "dex") player.Dex = statValue;
        if (statName == "int") player.Int = statValue;
        if (statName == "con") player.Con = statValue;

        ChoiceCheckResult result = _service.RollChoiceCheck(
            player,
            statName,
            baseChance: 40,
            difficulty: 1);

        Assert.That(result.StatName, Is.EqualTo(statName));
        Assert.That(result.SuccessChance, Is.InRange(5, 95));
        Assert.That(result.RolledNumber, Is.InRange(1, 100));
        Assert.That(result.Passed, Is.EqualTo(result.RolledNumber <= result.SuccessChance));
        Assert.That(result.Message, Does.Contain(statName.ToUpper()));
    }
}
