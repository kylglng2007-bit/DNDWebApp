[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Choose(int choiceIndex, string nextNodeId)
{
    var userId = GetActiveUserId();
    var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
    var nodes = _storyService.LoadStory();
    var currentNode = progress is null ? null : nodes.FirstOrDefault(node => node.Id == progress.CurrentNodeId);

    // Validate the exact choice button the player clicked using choiceIndex
    if (currentNode is null || choiceIndex < 0 || choiceIndex >= currentNode.Choices.Count)
        return BadRequest("That story choice is not valid.");

    var chosenChoice = currentNode.Choices[choiceIndex];
    if (chosenChoice.NextNodeId != nextNodeId || !nodes.Any(node => node.Id == nextNodeId))
        return BadRequest("That story choice is not valid.");

    // Keep Integration's pending-combat redirect flow if this choice triggers an enemy
    if (!string.IsNullOrWhiteSpace(chosenChoice.EnemyId))
    {
        TempData["PendingCombatChoiceIndex"] = choiceIndex;
        TempData["PendingCombatNextNodeId"] = nextNodeId;
        TempData["PendingCombatEnemyId"] = chosenChoice.EnemyId;
        TempData["PendingCombatChoiceText"] = chosenChoice.Text;
        return RedirectToAction(nameof(Index));
    }

    string targetNodeId = nextNodeId;
    bool? checkPassed = null;
    bool? combatWon = null;

    var player = await _dnd.Player.FirstOrDefaultAsync(p => p.UserId == userId);
    if (player != null)
    {
        int hpChangeToApply = chosenChoice.HpChange;

        if (!string.IsNullOrWhiteSpace(chosenChoice.RollStat))
        {
            ChoiceCheckResult check = _rngService.RollChoiceCheck(
                player,
                chosenChoice.RollStat,
                chosenChoice.BaseChance,
                chosenChoice.Difficulty
            );

            checkPassed = check.Passed;
            TempData["RollPassed"] = check.Passed;
            hpChangeToApply = check.Passed ? chosenChoice.HpChange : chosenChoice.FailHpChange;
        }

        if (hpChangeToApply != 0)
            player.CurrentHp = Math.Clamp(player.CurrentHp + hpChangeToApply, 0, player.MaxHp);

        if (chosenChoice.GoldChange != 0)
            player.Gold = Math.Max(0, player.Gold + chosenChoice.GoldChange);

        await _dnd.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(chosenChoice.GrantItemId) && !string.IsNullOrWhiteSpace(chosenChoice.ItemType))
        {
            _inventoryService.AddToInventory(
                userId,
                chosenChoice.GrantItemId,
                isWeapon: chosenChoice.ItemType.Equals("Weapon", StringComparison.OrdinalIgnoreCase),
                isArmor: chosenChoice.ItemType.Equals("Armor", StringComparison.OrdinalIgnoreCase),
                isConsumable: chosenChoice.ItemType.Equals("Consumable", StringComparison.OrdinalIgnoreCase)
            );
        }

        bool? outcome = combatWon ?? checkPassed;

        if (outcome == true && !string.IsNullOrWhiteSpace(chosenChoice.WinNextNodeId))
        {
            targetNodeId = chosenChoice.WinNextNodeId;
        }
        else if (outcome == false && !string.IsNullOrWhiteSpace(chosenChoice.LoseNextNodeId))
        {
            targetNodeId = chosenChoice.LoseNextNodeId;
        }
    }

    progress!.CurrentNodeId = targetNodeId;
    progress.UpdatedAtUtc = DateTime.UtcNow;
    await _db.SaveChangesAsync();

    return RedirectToAction(nameof(Index));
}