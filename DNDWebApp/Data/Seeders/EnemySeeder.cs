using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Data.Seeders
{
    public static class EnemySeeder
    {
        public static void Seed(DnDContext context)
        {
            if (context.Enemy.Any())
            {
                return; // Already has enemies, don't overwrite tweaks
            }

            var starterEnemies = new List<Enemies>
        {
            new Enemies
            {
                Id = "goblin-1",
                Name = "Goblin",
                Tier = "Common",
                CombatPower = 50,
                AttackPower = 12,
                AttackSpeed = 1.1,
                EvasionRate = 0.15,
                Defense = 5,
                CombatHp = 80,
                CritRate = 0.2
            },
            new Enemies
            {
                Id = "orc-1",
                Name = "Orc Brute",
                Tier = "Elite",
                CombatPower = 120,
                AttackPower = 24,
                AttackSpeed = 0.8,
                EvasionRate = 0.05,
                Defense = 12,
                CombatHp = 160,
                CritRate = 0.15
            },
            new Enemies
            {
                Id = "shadow-stalker-1",
                Name = "Shadow Stalker",
                Tier = "Boss",
                CombatPower = 210,
                AttackPower = 32,
                AttackSpeed = 1.4,
                EvasionRate = 0.25,
                Defense = 8,
                CombatHp = 220,
                CritRate = 0.35
            }
        };

            context.Enemy.AddRange(starterEnemies);
            context.SaveChanges();
        }
    }
}
