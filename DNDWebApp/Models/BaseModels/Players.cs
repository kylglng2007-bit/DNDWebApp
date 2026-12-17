using DNDWebApp.Models.CombatModels;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DNDWebApp.Models.BaseModels
{
    public class Players : CombatStats
    {
        // ACCOUNT
        [Key]
        [Required]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public string UserId { get; set; } = string.Empty;

        // STORY STATS
        public string Name { get; set; } = "Adventurer";
        public int MaxHp { get; set; } = 5;
        public int CurrentHp { get; set; } = 5;
        public int Gold { get; set; } = 0;

        // PLAYER STAT POINTS
        public int Str { get; set; } = 4;
        public int Dex { get; set; } = 4;
        public int Int { get; set; } = 4;
        public int Con { get; set; } = 4;

        // COMBAT STATS // Interface -> CombatStats
        public double CombatPower { get; set; }
        public double AttackPower { get; set; }
        public double AttackSpeed { get; set; }
        public double CombatHp { get; set; }
        public double Defense { get; set; }
        public double EvasionRate { get; set; }
        public double CritRate { get; set; }

        // EQUIPMENT
        public string? EquippedWeaponId { get; set; }
        public string? EquippedArmorId { get; set; }





    }
}