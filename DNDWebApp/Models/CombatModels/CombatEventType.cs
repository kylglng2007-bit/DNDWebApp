namespace DNDWebApp.Models.CombatModels
{
    public enum CombatEventType
    {
        Attack,
        Damage,
        Evade,
        Defeat
    }

    public class CombatEvent
    {
        public int Order { get; set; }
        public double Timestamp { get; set; }
        public CombatEventType EventType { get; set; }

        public bool ActorIsPlayer { get; set; }
        public bool TargetIsPlayer { get; set; }

        public double DamageAmount { get; set; }
        public double TargerCurrentHp { get; set; }
        public double TargetMaxHp { get; set; }
    }
}
