using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Data.Seeders
{
    public static class EnemySeeder
    {
        public static void Seed(DnDContext context)
        {
            var starterEnemies = new List<Enemies>
        {
            new Enemies
            {
                Id = "wild-wolf-1",
                Name = "Wild Wolf",
                Tier = "Common",
                CombatPower = 61.24,
                AttackPower = 12,
                AttackSpeed = 2,
                EvasionRate = 0.15,
                Defense = 5,
                CombatHp = 75,
                CritRate = 0.2
            },
            new Enemies
            {
                Id = "bandit-1",
                Name = "Bandit",
                Tier = "Common",
                CombatPower = 58.26,
                AttackPower = 10,
                AttackSpeed = 1.84,
                EvasionRate = 0.15,
                Defense = 5,
                CombatHp = 75,
                CritRate = 0.2
            },
            new Enemies
            {
                Id = "cultist-1",
                Name = "Cultist",
                Tier = "Elite",
                CombatPower = 68.47,
                AttackPower = 12,
                AttackSpeed = 1.92,
                EvasionRate = 0.05,
                Defense = 12,
                CombatHp = 90,
                CritRate = 0.15
            },
            new Enemies
            {
                Id = "corrupted-beast-1",
                Name = "Corrupted Beast",
                Tier = "Elite",
                CombatPower = 70.71,
                AttackPower = 10,
                AttackSpeed = 2,
                EvasionRate = 0.05,
                Defense = 12,
                CombatHp = 120,
                CritRate = 0.15
            },
            new Enemies
            {
                Id = "hollow-king-1",
                Name = "Hollow King",
                Tier = "Boss",
                CombatPower = 85.38,
                AttackPower = 14,
                AttackSpeed = 1.92,
                EvasionRate = 0.25,
                Defense = 8,
                CombatHp = 120,
                CritRate = 0.35
            }
        };

            var existingEnemyIds = context.Enemy
                .Select(enemy => enemy.Id)
                .ToHashSet(StringComparer.OrdinalIgnoreCase);
            var missingEnemies = starterEnemies
                .Where(enemy => !existingEnemyIds.Contains(enemy.Id))
                .ToList();

            if (missingEnemies.Count > 0)
            {
                context.Enemy.AddRange(missingEnemies);
                context.SaveChanges();
            }
        }
    }
}
