using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Data.Seeders
{
    public static class WeaponSeeder
    {
        public static void Seed(DnDContext context)
        {
            if (context.Weapon.Any()) return;

            var weapons = new List<Weapons>
            {
                new Weapons
                {
                    Id = "rusty-sword-1",
                    Name = "Rusty Sword",
                    Tier = "Common",
                    BaseAtkDmg = 10,
                    BaseAtkSpd = 1.0,
                    AddCritRate = 0.05,

                },
                new Weapons
                {
                    Id = "iron-dagger-1",
                    Name = "Iron Dagger",
                    Tier = "Common",
                    BaseAtkDmg = 7,
                    BaseAtkSpd = 1.5,
                    AddCritRate = 0.15,

                }
            };

            context.Weapon.AddRange(weapons);
            context.SaveChanges();
        }
    }
}