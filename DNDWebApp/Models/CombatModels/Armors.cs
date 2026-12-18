using System.ComponentModel.DataAnnotations;

namespace DNDWebApp.Models.CombatModels
{
    public class Armors : IItem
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

        // SCALING
        public bool IsDualScaled { get; set; }
        public bool IsStrMult { get; set; }
        public bool IsDexMult { get; set; }
        public bool IsIntMult { get; set; }
        public bool IsConMult { get; set; }


    }
}
