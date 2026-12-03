using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.CombatModels
{
    public class Enemies : CombatStats
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Id { get; set; }

        [Required]
        public string Tier { get; set; }


        // COMBAT STATS // Interface -> CombatStats
        public double CombatPower { get; set; }
        public double AttackPower { get; set; }
        public double AttackSpeed { get; set; }
        public double CombatHp { get; set; }
        public double Defense { get; set; }
        public double EvasionRate { get; set; }
        public double CritRate { get; set; }

    }
}
