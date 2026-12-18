using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.CombatModels
{
    public class Weapons : IItem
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

        // SCALING
        public bool IsDualScaled { get; set; }
        public bool IsStrMult { get; set; }
        public bool IsDexMult { get; set; }
        public bool IsIntMult { get; set; }
        public bool IsConMult { get; set; }
    }
}
