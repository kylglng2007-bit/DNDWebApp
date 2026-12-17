using DNDWebApp.Data;
using DNDWebApp.Data.DataBase;
using DNDWebApp.Models;
using DNDWebApp.Models.StoryModels;
using DNDWebApp.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;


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

    private string GetActiveUserId(string? overrideUserId = null)
    {
        if (!string.IsNullOrWhiteSpace(overrideUserId))
            return overrideUserId;

        var claimUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!string.IsNullOrWhiteSpace(claimUserId))
            return claimUserId;

        return "10001";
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

        await _playerService.CreateDefaultPlayerAsync(userId, "Adventurer");
        await SaveProgressAsync(nodes[0].Id);

        TempData.Remove("CombatResultJson");
        TempData.Remove("CombatRoll");
        TempData.Remove("CombatMultiplier");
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
    [HttpGet]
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
                    var nextId = choice.NextNodeId?.Trim(); // swap NextNodeId if named differently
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
                chances.Add(null); // no roll for this button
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

        ViewBag.Chances = chances;
        ViewBag.WinChances = winChances;
        ViewBag.CurrentHp = player?.CurrentHp ?? 0;
        ViewBag.MaxHp = player?.MaxHp ?? 0;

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

        // Pause before combat so the player can choose Keep Base (10) vs. Roll d20
        if (!string.IsNullOrWhiteSpace(chosenChoice.EnemyId))
        {
            TempData["PendingCombatChoiceIndex"] = choiceIndex;
            TempData["PendingCombatNextNodeId"] = nextNodeId;
            TempData["PendingCombatEnemyId"] = chosenChoice.EnemyId;
            TempData["PendingCombatChoiceText"] = chosenChoice.Text;
            return RedirectToAction(nameof(Index));
        }

        // >>> 1. Declare these outside `if (player != null)` <<<
        string targetNodeId = nextNodeId;
        bool? checkPassed = null;
        bool? combatWon = null;

        // Load the player and apply stat rolls, HP/Gold changes, items, and combat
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

                checkPassed = check.Passed; // >>> 2. Assign checkPassed <<<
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
        }

        progress!.CurrentNodeId = nextNodeId;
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
        if (player != null)
        {
            if (chosenChoice.HpChange != 0)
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

            var enemy = _combatService.GetEnemyById(chosenChoice.EnemyId);
            if (enemy != null)
            {
                var playerCombatant = _combatService.ToCombatant(player);
                var enemyCombatant = _combatService.ToCombatant(enemy);

                int preFightRoll = rollDice ? _rngService.RollDie(20) : 10;
                double combatMultiplier = _rngService.GetCombatMultiplier(preFightRoll);

                    playerCombatant.AttackPower = Math.Round(playerCombatant.AttackPower * combatMultiplier, 2);
                    playerCombatant.MaxCombatHp = Math.Round(playerCombatant.MaxCombatHp * combatMultiplier, 2);
                    playerCombatant.CurrentCombatHp = playerCombatant.MaxCombatHp;

                TempData["CombatRoll"] = preFightRoll;
                TempData["CombatRollMode"] = rollDice ? "Rolled d20" : "Base 10";
                TempData["CombatMultiplier"] = combatMultiplier.ToString("0.##");

                    var combatResult = _combatService.SimulateCombat(playerCombatant, enemyCombatant);
                    combatWon = combatResult.PlayerWon; // >>> 3. Assign combatWon <<<

                if (!combatResult.PlayerWon)
                {
                    player.CurrentHp = Math.Clamp(player.CurrentHp - 1, 0, player.MaxHp);
                    await _dnd.SaveChangesAsync();
                }

                    TempData["CombatResultJson"] = System.Text.Json.JsonSerializer.Serialize(combatResult);
                }
            }

            // >>> 4. Resolve branch target <<<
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

        // >>> 5. Use targetNodeId when saving progress and redirecting <<<
        progress!.CurrentNodeId = targetNodeId;
        await _db.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AllScenes() => View(_storyService.LoadStory());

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