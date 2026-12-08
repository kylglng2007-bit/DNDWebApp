using DNDWebApp.Data.DataBase;
using DNDWebApp.Models.CombatModels;
using DNDWebApp.Models.BaseModels;

namespace DNDWebApp.Data.Seeders
{
    public static class ConsumableSeeder
    {
        public static void Seed(DnDContext context)
        {
            if (context.Consumable.Any()) return;

            var consumables = new List<Consumables>
            {
                new Consumables
                {
                    Id = "tome-of-strength-1",
                    Name = "Tome of Strength",
                    StrBuff = 1,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 0
                },
                new Consumables
                {
                    Id = "manual-of-quickness-1",
                    Name = "Manual of Quickness",
                    StrBuff = 0,
                    DexBuff = 1,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 0
                },
                new Consumables
                {
                    Id = "manual-of-health-1",
                    Name = "Manual of Bodily Health",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 1,
                    IntBuff = 0,
                    HealAmount = 0
                },
                new Consumables
                {
                    Id = "tome-of-clear-thought-1",
                    Name = "Tome of Clear Thought",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 1,
                    HealAmount = 0
                },

                // 2 Health Potions (1 Small, 1 Big)
                new Consumables
                {
                    Id = "small-health-potion-1",
                    Name = "Small Health Potion",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 1
                },
                new Consumables
                {
                    Id = "big-health-potion-1",
                    Name = "Greater Health Potion",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 2
                },

                // Food Consumables
                new Consumables
                {
                    Id = "travelers-rations-1",
                    Name = "Traveler's Rations",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 1
                },
                new Consumables
                {
                    Id = "roasted-venison-1",
                    Name = "Roasted Venison",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 1
                },
                new Consumables
                {
                    Id = "hearty-stew-1",
                    Name = "Hearty Tavern Stew",
                    StrBuff = 0,
                    DexBuff = 0,
                    ConBuff = 0,
                    IntBuff = 0,
                    HealAmount = 2
                }

            };

            context.Consumable.AddRange(consumables);
            context.SaveChanges();
        }
    }
}