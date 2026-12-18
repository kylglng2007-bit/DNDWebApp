namespace DNDWebApp.Models.CombatModels
{
    public interface CombatStats
    {
        public double CombatPower { get; set; }
        public double AttackPower { get; set; }
        public double AttackSpeed { get; set; }
        public double CombatHp { get; set; }
        public double Defense { get; set; }
        public double EvasionRate { get; set; }
        public double CritRate { get; set; }

    }
}
