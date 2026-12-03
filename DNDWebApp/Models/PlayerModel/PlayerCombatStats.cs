using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Models.BaseModels
{
    public class PlayerCombatStats : CombatStats
    {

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