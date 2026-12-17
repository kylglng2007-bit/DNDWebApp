using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.BaseModels;

namespace DNDWebApp.Data.Seeders
{
    public static class PlayerSeeder
    {
        public static void Seed(DnDContext context)
        {
            if (context.Player.Any()) return;

            var players = new List<Players>
            {
                new Players
                {
                    UserId = "10001",
                    MaxHp = 5,
                    CurrentHp = 5,
                    Name = "Adventurer",
                    Gold = 100,
                    Str = 4,
                    Dex = 4,
                    Int = 4,
                    Con = 4,
                    CombatPower = 120,
                    AttackPower = 24,
                    AttackSpeed = 0.8,
                    EvasionRate = 0.05,
                    Defense = 12,
                    CombatHp = 160,
                    CritRate = 0.15,
                    EquippedWeaponId = "iron-dagger-1",
                    EquippedArmorId = "leather-vest-1"
                    
                },

            };

            context.Player.AddRange(players);
            context.SaveChanges();
        }
    }
}