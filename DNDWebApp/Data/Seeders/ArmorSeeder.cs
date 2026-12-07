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

                },
                new Armors
                {
                    Id = "leather-vest-1",
                    Name = "Leather Vest",
                    Tier = "Common",
                    BaseHpAdd = 25,
                    BaseDef = 5,
                    EvasionRate = 0.10,

                },
                new Armors
                {
                    Id = "iron-plate-1",
                    Name = "Iron Plate",
                    Tier = "Rare",
                    BaseHpAdd = 60,
                    BaseDef = 14,
                    EvasionRate = 0.0,

                }
            };

            context.Armor.AddRange(armors);
            context.SaveChanges();
        }
    }
}