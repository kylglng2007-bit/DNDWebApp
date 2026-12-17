public class StoryChoice
{
    public string Text { get; set; } = string.Empty;
    public string NextNodeId { get; set; } = string.Empty;

    // Optional triggers
    public string? EnemyId { get; set; }
    public string? GrantItemId { get; set; }
    public string? ItemType { get; set; } // "Weapon", "Armor", "Consumable"
    public int HpChange { get; set; }
    public int GoldChange { get; set; }

    // Optional stat check
    public string? RollStat { get; set; }     // "dex", "str", "int", "con"
    public int BaseChance { get; set; } = 40;
    public int Difficulty { get; set; } = 1;
    public int FailHpChange { get; set; }    // example: -1 on fail

    // CHECK RESULT
    public string? WinNextNodeId { get; set; }
    public string? LoseNextNodeId { get; set; }
    public string? SuccessText { get; set; }
    public string? FailText { get; set; }
}