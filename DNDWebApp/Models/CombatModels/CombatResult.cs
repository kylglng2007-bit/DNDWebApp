namespace DNDWebApp.Models.CombatModels
{
    public class CombatResult
    {
        public string PlayerName { get; set; } = string.Empty;
        public string EnemyName { get; set; } = string.Empty;

        public double PlayerMaxHp { get; set; }
        public double EnemyMaxHp { get; set; }
        public double PlayerFinalHp { get; set; }
        public double EnemyFinalhp { get; set; }

        public bool PlayerWon { get; set; }
        public double DurationSeconds { get; set; }

        public List<CombatEvent> Events { get; set; } = new();
    }
}
