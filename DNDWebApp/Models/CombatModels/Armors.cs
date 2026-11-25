using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.CombatModels
{
    public class Armors
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Id { get; set; }

        [Required]
        public string Tier { get; set; }

        // ARMOR STATS
        public double BaseHpAdd { get; set; }
        public double BaseDef { get; set; } // Reduce dmg taken
        public double EvasionRate { get; set; } 

        public double StrMult { get; set; } = 1;
        public double DexMult { get; set; } = 1;
        public double IntMult { get; set; } = 1;
        public double ConMult { get; set; } = 1;
    }
}
