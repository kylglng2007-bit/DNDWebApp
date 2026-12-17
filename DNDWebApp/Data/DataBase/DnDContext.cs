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

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Inventories>(entity =>
            {
                entity.HasKey(i => new { i.UserId, i.SlotNumber });

                entity.ToTable(t => t.HasCheckConstraint(
                    "CK_Inventories_SlotNumber_Range",
                    "[SlotNumber] >= 1 AND [SlotNumber] <= 8"));
            });
        }
    }
}