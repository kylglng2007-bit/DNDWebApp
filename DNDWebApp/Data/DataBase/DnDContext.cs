using DNDWebApp.Models.CombatModels;
using DNDWebApp.Models.BaseModels;
using Microsoft.EntityFrameworkCore;

namespace DNDWebApp.Data.DataBase
{
    
    public class DnDContext : DbContext
    {

        public DnDContext(DbContextOptions<DnDContext> options) : base(options)
        {
        }

        public DbSet<Enemies> Enemy { get; set; }
        public DbSet<Armors> Armor { get; set; }
        public DbSet<Weapons> Weapon { get; set; }
        public DbSet<Players> Player { get; set; }
        public DbSet<Consumables> Consumable { get; set; }
        public DbSet<Inventories> Inventory { get; set; }



    }
}
