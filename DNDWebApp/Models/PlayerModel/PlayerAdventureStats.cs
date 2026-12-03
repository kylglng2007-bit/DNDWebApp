using DNDWebApp.Models.CombatModels;

namespace DNDWebApp.Models.BaseModels
{
    public class PlayerAdventureStats
    {

        // STORY STATS
        public int MaxHp { get; set; } = 5;
        public int CurrentHp { get; set; } = 5;
        public string Name { get; set; } = "Adventurer";
        public int Gold { get; set; } = 0;

    }
}
