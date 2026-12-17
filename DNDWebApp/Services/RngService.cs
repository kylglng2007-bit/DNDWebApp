using DNDWebApp.Models.BaseModels;

namespace DNDWebApp.Services
{
    public class ChoiceCheckResult
    {
        public string StatName { get; set; } = string.Empty;
        public int SuccessChance { get; set; } // 0 to 100
        public int RolledNumber { get; set; }  // 1 to 100
        public bool Passed { get; set; }
        public string Message { get; set; } = string.Empty;
    }

    public class RngService
    {
        private Random _rng = new Random();

        // Rolls a die with any number of sides (e.g. 20 gives 1 to 20)
        public int RollDie(int sides)
        {
            return _rng.Next(1, sides + 1);
        }

        // 1. COMBAT D20 ROLL (1 = super weak, 10 = normal, 20 = super strong)
        public double GetCombatMultiplier(int diceRoll)
        {
            if (diceRoll <= 1)
            {
                return 0.15; // almost guaranteed loss
            }
            if (diceRoll >= 20)
            {
                return 2.50; // huge boost / guaranteed win
            }
            if (diceRoll < 10)
            {
                // Example: roll 9 -> 0.95, roll 5 -> 0.75
                return 1.0 - ((10 - diceRoll) * 0.05);
            }

            // roll is 10 to 19
            // Example: roll 10 -> 1.0, roll 15 -> 1.5
            return 1.0 + ((diceRoll - 10) * 0.10);
        }

        // 2. STORY CHOICE % CHANCE (shows player their odds)
        public int GetSuccessChance(int statValue, int baseChance, int difficulty)
        {
            int chance = baseChance + (statValue * 2) - (difficulty * 5);

            // Keep chance between 5% and 95%
            if (chance < 5)
            {
                chance = 5;
            }
            if (chance > 95)
            {
                chance = 95;
            }

            return chance;
        }

        // 3. ACTUALLY ROLL FOR A STORY CHOICE (1 to 100)
        public ChoiceCheckResult RollChoiceCheck(Players player, string statName, int baseChance, int difficulty)
        {
            // Get the player's stat
            int statValue = 0;
            string name = statName.ToLower();

            if (name == "str") statValue = player.Str;
            else if (name == "dex") statValue = player.Dex;
            else if (name == "int") statValue = player.Int;
            else if (name == "con") statValue = player.Con;

            // Calculate chance and roll 1 to 100
            int chance = GetSuccessChance(statValue, baseChance, difficulty);
            int roll = _rng.Next(1, 101);
            bool passed = roll <= chance;

            string resultText = passed ? "Success!" : "Failed!";

            return new ChoiceCheckResult
            {
                StatName = statName,
                SuccessChance = chance,
                RolledNumber = roll,
                Passed = passed,
                Message = $"{statName.ToUpper()} Check ({chance}% chance): Rolled {roll} - {resultText}"
            };
        }
    }
}