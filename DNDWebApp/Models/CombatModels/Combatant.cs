

namespace DNDWebApp.Models.CombatModels
{
    public class Combatant
    {
        public string Name { get; set; } = string.Empty;
        public bool IsPlayer { get; set; }

        // COMBAT MECHANICS
        public bool IsAlive => CurrentCombatHp > 0;
        public double MaxCombatHp { get; set; }
        public double CurrentCombatHp { get; set; }
        public double AttackPower { get; set; }
        public double EvasionRate { get; set; }
        public double AttackSpeed { get; set; }
        public double CritRate { get; set; } = 0.15;
        public double Defense { get; set; }
        public double CooldownSeconds => AttackSpeed > 0 ? 1.0 / AttackSpeed : 9999.0;
        public double NextAttackTime { get; set;  }

        // STAT POINTS
        public int Str { get; set; } 
        public int Dex { get; set; } 
        public int Int { get; set; }
        public int Con { get; set; } 

        public Combatant(
            string name,
            bool isPlayer,
            double maxCombatHp,
            double attackPower,
            double defense,
            int str,
            int dex, 
            int intel,
            int con,
            double evasionRate = 0,
            double attackSpeed = 0,
            double critRate = 0.15
            
        
            )
        {
            Name = name;
            IsPlayer = isPlayer;
            MaxCombatHp = maxCombatHp;
            CurrentCombatHp = maxCombatHp;
            AttackPower = attackPower;
            EvasionRate = evasionRate;
            AttackSpeed = attackSpeed;
            NextAttackTime = CooldownSeconds;
            CritRate = critRate;
            Defense = defense;
            Str = str;
            Dex = dex;
            Int = intel;
            Con = con;
           
        }
    }
}
