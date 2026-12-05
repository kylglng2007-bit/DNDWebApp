using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.CombatModels
{
    public class Weapons
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Id { get; set; }

        [Required]
        public string Tier { get; set; }

        // WEAPON STATS

        public double BaseAtkDmg { get; set; }
        public double BaseAtkSpd { get; set; } // FIXED PER WEAPON
        public double AddCritRate { get; set; } // ADDITIONAL CRIT TO THE BASE

        // MULTIPLIES AtkDmg

        public double StrMult { get; set; } = 1;
        public double DexMult { get; set; } = 1;
        public double IntMult { get; set; } = 1;
        public double ConMult { get; set; } = 1;
    }
}
