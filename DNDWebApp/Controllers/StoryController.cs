using DNDWebApp.Data;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Models;
using DNDWebApp.Models.StoryModels;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DNDWebApp.Controllers;

[Authorize]
public sealed class StoryController : Controller
{
    private readonly StoryService _storyService;
    private readonly ApplicationDbContext _db;
    private readonly DnDContext _dnd;
    private readonly CombatService _combatService;
    private readonly InventoryService _inventoryService;
    private readonly RngService _rngService;
    private readonly PlayerService _playerService;

    public StoryController(
        StoryService storyService,
        ApplicationDbContext db,
        DnDContext dnd,
        CombatService combatService,
        InventoryService inventoryService,
        RngService rngService,
        PlayerService playerService)
    {
        _storyService = storyService;
        _db = db;
        _dnd = dnd;
        _combatService = combatService;
        _inventoryService = inventoryService;
        _rngService = rngService;
        _playerService = playerService;
    }

    private string GetActiveUserId()
    {
        return User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException("The authenticated user is missing its identifier.");
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        var nodes = _storyService.LoadStory();
        var savedNode = progress is null ? null : nodes.FirstOrDefault(node => node.Id == progress.CurrentNodeId);

        return View(new StoryDashboardViewModel
        {
            HasSavedProgress = savedNode is not null,
            CurrentNodeTitle = savedNode?.Title,
            UpdatedAtUtc = savedNode is null ? null : progress!.UpdatedAtUtc
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> NewStory()
    {
        var nodes = _storyService.LoadStory();
        if (nodes.Count == 0)
            return Content("No story found. Please check the Stories directory.");

        var userId = GetActiveUserId();

        var oldInventory = await _dnd.Inventory
            .Where(i => i.UserId == userId)
            .ToListAsync();
        if (oldInventory.Count > 0)
        {
            _dnd.Inventory.RemoveRange(oldInventory);
            await _dnd.SaveChangesAsync();
        }

        var oldPlayers = await _dnd.Player
            .Where(p => p.UserId == userId)
            .ToListAsync();
        if (oldPlayers.Count > 0)
        {
            _dnd.Player.RemoveRange(oldPlayers);
            await _dnd.SaveChangesAsync();
        }

        await _playerService.CreateDefaultPlayerAsync(userId, User.Identity?.Name);
        await SaveProgressAsync(nodes[0].Id);

        TempData.Remove("CombatResultJson");
        TempData.Remove("CombatRoll");
        TempData.Remove("CombatRollMode");
        TempData.Remove("CombatMultiplier");
        TempData.Remove("CombatWinRate");
        TempData.Remove("RollPassed");

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume()
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        if (progress is null || !_storyService.LoadStory().Any(node => node.Id == progress.CurrentNodeId))
            return RedirectToAction(nameof(Dashboard));

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        if (progress is null)
            return RedirectToAction(nameof(Dashboard));

        var currentNode = _storyService.LoadStory().FirstOrDefault(node => node.Id == progress.CurrentNodeId);
        if (currentNode is null)
            return RedirectToAction(nameof(Dashboard));

        // PROGRESS BAR
        var storyNodes = _storyService.LoadStory();
        var nodeMap = storyNodes.ToDictionary(n => n.Id?.Trim() ?? "", StringComparer.OrdinalIgnoreCase);

        // 1. Compute real depth (step number) of every node using BFS from the first node
        var depthMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        if (storyNodes.Count > 0)
        {
            var startId = storyNodes[0].Id?.Trim() ?? "";
            var queue = new Queue<string>();
            depthMap[startId] = 1;
            queue.Enqueue(startId);

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();
                if (!nodeMap.TryGetValue(currentId, out var node) || node.Choices == null)
                    continue;

                int nextDepth = depthMap[currentId] + 1;
                foreach (var choice in node.Choices)
                {
                    var nextId = choice.NextNodeId?.Trim();
                    if (!string.IsNullOrEmpty(nextId) && !depthMap.ContainsKey(nextId))
                    {
                        depthMap[nextId] = nextDepth;
                        queue.Enqueue(nextId);
                    }
                }
            }
        }

        // 2. Current scene is the player's depth; total scenes is the max depth of the story
        var currentKey = progress.CurrentNodeId?.Trim() ?? "";
        int currentScene = depthMap.TryGetValue(currentKey, out var d) ? d : 1;
        int totalScenes = depthMap.Values.Any() ? depthMap.Values.Max() : 1;

        int progressPercent = Math.Clamp(
            (int)Math.Round((double)currentScene / totalScenes * 100),
            0,
            100
        );

        ViewBag.CurrentScene = currentScene;
        ViewBag.TotalScenes = totalScenes;
        ViewBag.ProgressPercent = progressPercent;

        var player = await _dnd.Player.FirstOrDefaultAsync(p => p.UserId == userId);
        var pendingChoiceIndex = int.TryParse(TempData["PendingCombatChoiceIndex"]?.ToString(), out var parsedChoiceIndex)
            ? parsedChoiceIndex
            : -1;
        var pendingNextNodeId = TempData["PendingCombatNextNodeId"]?.ToString();
        var pendingEnemyId = TempData["PendingCombatEnemyId"]?.ToString();
        if (pendingChoiceIndex >= 0 && pendingChoiceIndex < currentNode.Choices.Count)
        {
            var storyChoice = currentNode.Choices[pendingChoiceIndex];
            if (!string.IsNullOrWhiteSpace(pendingNextNodeId)
                && storyChoice.NextNodeId == pendingNextNodeId
                && !string.IsNullOrWhiteSpace(storyChoice.EnemyId))
            {
                pendingEnemyId = storyChoice.EnemyId;
            }
        }

        var pendingEnemy = string.IsNullOrWhiteSpace(pendingEnemyId)
            ? null
            : await _dnd.Enemy.FirstOrDefaultAsync(enemy => enemy.Id == pendingEnemyId);
        if (pendingChoiceIndex >= 0 && !string.IsNullOrWhiteSpace(pendingEnemyId) && pendingEnemy is null)
        {
            return Problem($"The story encounter enemy '{pendingEnemyId}' was not found. Check the story EnemyId and run the enemy seeder.");
        }

        var playerCombatant = player is null ? null : _combatService.ToCombatant(player);
        var chances = new List<int?>();
        var winChances = new List<int?>();

        foreach (var choice in currentNode.Choices)
        {
            if (player != null && !string.IsNullOrWhiteSpace(choice.RollStat))
            {
                int statValue = 0;
                string name = choice.RollStat.ToLower();

                if (name == "str") statValue = player.Str;
                else if (name == "dex") statValue = player.Dex;
                else if (name == "int") statValue = player.Int;
                else if (name == "con") statValue = player.Con;

                chances.Add(_rngService.GetSuccessChance(statValue, choice.BaseChance, choice.Difficulty));
            }
            else
            {
                chances.Add(null);
            }

            if (player != null && !string.IsNullOrWhiteSpace(choice.EnemyId))
            {
                winChances.Add(_combatService.EstimateWinChance(player, choice.EnemyId));
            }
            else
            {
                winChances.Add(null);
            }
        }

        ViewBag.Chances = chances;
        ViewBag.WinChances = winChances;
        ViewBag.CurrentHp = player?.CurrentHp ?? 0;
        ViewBag.MaxHp = player?.MaxHp ?? 0;
        ViewBag.PlayerIsDead = player is not null && player.CurrentHp <= 0;
        ViewBag.PlayerStrength = player?.Str ?? 0;
        ViewBag.PlayerDexterity = player?.Dex ?? 0;
        ViewBag.PlayerIntelligence = player?.Int ?? 0;
        ViewBag.PlayerConstitution = player?.Con ?? 0;
        var playerName = string.IsNullOrWhiteSpace(player?.Name) ? User.Identity?.Name : player.Name;
        playerName = string.IsNullOrWhiteSpace(playerName) ? "Adventurer" : playerName;
        ViewBag.PlayerName = playerName;
        ViewBag.PlayerInitial = playerName.Trim()[..1].ToUpperInvariant();
        var storyBackgroundFile = currentNode.Id switch
        {
            "MS01" => "Reawakining Scene camp.jpg",
            "MS02-A" => "Blacksmith - MS02.jpg",
            "MS04" or "MS04-A" or "MS04-A1" or "MS04-A2" or "MS04-B" => "Fallen camp - MS04.jpg",
            "MS07" or "MS07-A" or "MS07-B" or "MS07-REWARD" => "Burning kingdom.jpg",
            _ => null
        };
        ViewBag.StoryBackgroundUrl = storyBackgroundFile is null
            ? null
            : Url.Content($"~/images/Story background/{Uri.EscapeDataString(storyBackgroundFile)}");
        ViewBag.FightPlayerName = User.Identity?.Name ?? player?.Name ?? "Adventurer";
        ViewBag.FightWeaponId = player?.EquippedWeaponId ?? "unarmed";
        ViewBag.FightPlayerMaxHp = playerCombatant?.MaxCombatHp ?? player?.MaxHp ?? 1;
        ViewBag.FightPlayerCurrentHp = playerCombatant?.CurrentCombatHp ?? player?.CurrentHp ?? 1;
        ViewBag.FightPlayerAttack = playerCombatant?.AttackPower ?? 0;
        ViewBag.FightEnemyName = pendingEnemy?.Name ?? "Enemy";
        ViewBag.FightEnemyId = pendingEnemy?.Id ?? string.Empty;
        var enemyCombatant = pendingEnemy is null ? null : _combatService.ToCombatant(pendingEnemy);
        ViewBag.FightEnemyMaxHp = enemyCombatant?.MaxCombatHp ?? 1;
        ViewBag.FightEnemyAttack = enemyCombatant?.AttackPower ?? 0;
        var storedWinRate = TempData["CombatWinRate"];
        ViewBag.FightWinRate = storedWinRate is not null
            ? Convert.ToInt32(storedWinRate)
            : pendingChoiceIndex >= 0 && pendingChoiceIndex < winChances.Count
                ? winChances[pendingChoiceIndex] ?? 50
                : 50;

        return View(currentNode);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Choose(int choiceIndex, string nextNodeId)
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        var nodes = _storyService.LoadStory();
        var currentNode = progress is null ? null : nodes.FirstOrDefault(node => node.Id == progress.CurrentNodeId);

        if (currentNode is null || choiceIndex < 0 || choiceIndex >= currentNode.Choices.Count)
            return BadRequest("That story choice is not valid.");

        var chosenChoice = currentNode.Choices[choiceIndex];
        if (chosenChoice.NextNodeId != nextNodeId || !nodes.Any(node => node.Id == nextNodeId))
            return BadRequest("That story choice is not valid.");

        var player = await _dnd.Player.FirstOrDefaultAsync(p => p.UserId == userId);
        if (player is { CurrentHp: <= 0 })
            return BadRequest("A defeated character must start a new story.");

        // Pause before combat so the player can choose Keep Base (10) vs. Roll d20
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

            if (checkPassed == true && !string.IsNullOrWhiteSpace(chosenChoice.WinNextNodeId))
            {
                targetNodeId = chosenChoice.WinNextNodeId;
            }
            else if (checkPassed == false && !string.IsNullOrWhiteSpace(chosenChoice.LoseNextNodeId))
            {
                targetNodeId = chosenChoice.LoseNextNodeId;
            }
        }

        progress!.CurrentNodeId = targetNodeId;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResolveCombat(int choiceIndex, string nextNodeId, bool rollDice = false)
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        var nodes = _storyService.LoadStory();
        var currentNode = progress is null ? null : nodes.FirstOrDefault(node => node.Id == progress.CurrentNodeId);

        if (currentNode is null || choiceIndex < 0 || choiceIndex >= currentNode.Choices.Count)
            return BadRequest("That story choice is not valid.");

        var chosenChoice = currentNode.Choices[choiceIndex];
        if (chosenChoice.NextNodeId != nextNodeId || string.IsNullOrWhiteSpace(chosenChoice.EnemyId))
            return BadRequest("That combat choice is not valid.");

        var player = await _dnd.Player.FirstOrDefaultAsync(p => p.UserId == userId);
        if (player is null)
            return BadRequest("No player profile exists for the authenticated user.");
        if (player.CurrentHp <= 0)
            return BadRequest("A defeated character must start a new story.");
        player.Name = User.Identity?.Name ?? player.Name;

        var enemy = await _dnd.Enemy.FirstOrDefaultAsync(item => item.Id == chosenChoice.EnemyId);
        if (enemy is null)
            return BadRequest("The enemy configured for this story encounter was not found.");

        // Apply only pre-fight penalties (never rewards before combat resolves)
        if (chosenChoice.HpChange < 0)
        {
            player.CurrentHp = Math.Clamp(player.CurrentHp + chosenChoice.HpChange, 0, player.MaxHp);
            await _dnd.SaveChangesAsync();
        }

        var playerCombatant = _combatService.ToCombatant(player);
        var enemyCombatant = _combatService.ToCombatant(enemy);
        TempData["CombatWinRate"] = _combatService.EstimateWinChance(player, enemy.Id);

        int preFightRoll = rollDice ? _rngService.RollDie(20) : 10;
        double combatMultiplier = _rngService.GetCombatMultiplier(preFightRoll);

        playerCombatant.AttackPower = Math.Round(playerCombatant.AttackPower * combatMultiplier, 2);
        playerCombatant.MaxCombatHp = Math.Round(playerCombatant.MaxCombatHp * combatMultiplier, 2);
        playerCombatant.CurrentCombatHp = playerCombatant.MaxCombatHp;

        TempData["CombatPlayerAttack"] = playerCombatant.AttackPower.ToString(System.Globalization.CultureInfo.InvariantCulture);
        TempData["CombatEnemyAttack"] = enemyCombatant.AttackPower.ToString(System.Globalization.CultureInfo.InvariantCulture);
        TempData["CombatPlayerMaxHp"] = playerCombatant.MaxCombatHp.ToString(System.Globalization.CultureInfo.InvariantCulture);
        TempData["CombatEnemyMaxHp"] = enemyCombatant.MaxCombatHp.ToString(System.Globalization.CultureInfo.InvariantCulture);
        TempData["CombatRoll"] = preFightRoll;
        TempData["CombatRollMode"] = rollDice ? "Rolled d20" : "Base 10";
        TempData["CombatMultiplier"] = combatMultiplier.ToString("0.##");

        var combatResult = _combatService.SimulateCombat(playerCombatant, enemyCombatant);
        TempData.Remove("PendingCombatChoiceIndex");
        TempData.Remove("PendingCombatNextNodeId");
        TempData.Remove("PendingCombatEnemyId");
        TempData.Remove("PendingCombatChoiceText");

        TempData["CombatResultJson"] = System.Text.Json.JsonSerializer.Serialize(combatResult);
        TempData["CombatStoryScene"] = currentNode.Title;
        TempData["CombatWeaponId"] = player.EquippedWeaponId ?? "unarmed";
        TempData["CombatEnemyId"] = enemy.Id;
        TempData["CombatEnemyName"] = enemy.Name;

        string targetNodeId = nextNodeId;

        if (combatResult.PlayerWon)
        {
            if (chosenChoice.HpChange > 0)
                player.CurrentHp = Math.Clamp(player.CurrentHp + chosenChoice.HpChange, 0, player.MaxHp);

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

            if (!string.IsNullOrWhiteSpace(chosenChoice.WinNextNodeId))
                targetNodeId = chosenChoice.WinNextNodeId;
        }
        else
        {
            player.CurrentHp = Math.Clamp(player.CurrentHp - 1, 0, player.MaxHp);
            await _dnd.SaveChangesAsync();

            // Game over only at 0 HP; otherwise continue/flee to nextNodeId with no rewards
            targetNodeId = (player.CurrentHp <= 0 && !string.IsNullOrWhiteSpace(chosenChoice.LoseNextNodeId))
                ? chosenChoice.LoseNextNodeId
                : nextNodeId;
        }

        progress!.CurrentNodeId = targetNodeId;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    private async Task SaveProgressAsync(string nodeId)
    {
        var userId = GetActiveUserId();
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        if (progress is null)
        {
            _db.StoryProgress.Add(new UserStoryProgress { UserId = userId, CurrentNodeId = nodeId });
        }
        else
        {
            progress.CurrentNodeId = nodeId;
            progress.UpdatedAtUtc = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync();
    }
}