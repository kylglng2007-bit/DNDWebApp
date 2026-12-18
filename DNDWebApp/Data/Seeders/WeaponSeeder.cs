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
                    BaseAtkSpd = 1.50,
                    AddCritRate = 0.05,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true
                },
                new Weapons
                {
                    Id = "wooden-club-1",
                    Name = "Wooden Club",
                    Tier = "Common",
                    BaseAtkDmg = 12,
                    BaseAtkSpd = 1.70,
                    AddCritRate = 0.15,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true
                },
                new Weapons
                {
                    Id = "apprentice-staff-1",
                    Name = "Apprentice Staff",
                    Tier = "Common",
                    BaseAtkDmg = 8,
                    BaseAtkSpd = 2.00,
                    AddCritRate = 0.50,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = true,
                    IsStrMult = false
                },
                new Weapons
                {
                    Id = "long-bow-1",
                    Name = "Long Bow",
                    Tier = "Uncommon",
                    BaseAtkDmg = 8,
                    BaseAtkSpd = 1,
                    AddCritRate = 0.15,
                    IsConMult = false,
                    IsDexMult = true,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = false
                },
                new Weapons
                {
                    Id = "battle-axe-1",
                    Name = "Battle Axe",
                    Tier = "Uncommon",
                    BaseAtkDmg = 15,
                    BaseAtkSpd = 1.50,
                    AddCritRate = 0.15,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true
                },
                new Weapons
                {
                    Id = "iron-dagger-1",
                    Name = "Iron Dagger",
                    Tier = "Uncommon",
                    BaseAtkDmg = 10,
                    BaseAtkSpd = 1.50,
                    AddCritRate = 0.15,
                    IsConMult = false,
                    IsDexMult = true,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = false
                },
                new Weapons
                {
                    Id = "magical-sword-1",
                    Name = "Magical Sword",
                    Tier = "Rare",
                    BaseAtkDmg = 15,
                    BaseAtkSpd = 1.50,
                    AddCritRate = 0.45,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true
                },
            };  

            context.Weapon.AddRange(weapons);
            context.SaveChanges();
        }
    }
}