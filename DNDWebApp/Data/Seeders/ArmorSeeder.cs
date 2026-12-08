using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Data.Seeders
{
    public static class ArmorSeeder
    {
        public static void Seed(DnDContext context)
        {
            if (context.Armor.Any()) return;

            var armors = new List<Armors>
            {
                new Armors
                {
                    Id = "cloth-tunic-1",
                    Name = "Cloth Tunic",
                    Tier = "Common",
                    BaseHpAdd = 15,
                    BaseDef = 2,
                    EvasionRate = 0.05,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true

                },
                new Armors
                {
                    Id = "leather-vest-1",
                    Name = "Leather Vest",
                    Tier = "Common",
                    BaseHpAdd = 25,
                    BaseDef = 5,
                    EvasionRate = 0.10,
                    IsConMult = false,
                    IsDexMult = true,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = false

                },
                new Armors
                {
                    Id = "iron-plate-1",
                    Name = "Iron Plate",
                    Tier = "Rare",
                    BaseHpAdd = 60,
                    BaseDef = 14,
                    EvasionRate = 0.0,
                    IsConMult = false,
                    IsDexMult = false,
                    IsDualScaled = false,
                    IsIntMult = false,
                    IsStrMult = true

                }
            };

            context.Armor.AddRange(armors);
            context.SaveChanges();
        }
    }
}