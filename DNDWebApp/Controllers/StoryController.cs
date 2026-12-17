using DNDWebApp.Data;
using DNDWebApp.Models;
using DNDWebApp.Services;
using DNDWebApp.Models.StoryModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace DNDWebApp.Controllers;

[Authorize]
public sealed class StoryController : Controller
{
    private readonly StoryService _storyService;
    private readonly ApplicationDbContext _db;

    public StoryController(StoryService storyService, ApplicationDbContext db)
    {
        _storyService = storyService;
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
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

        await SaveProgressAsync(nodes[0].Id);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Resume()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        if (progress is null || !_storyService.LoadStory().Any(node => node.Id == progress.CurrentNodeId))
            return RedirectToAction(nameof(Dashboard));

        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        if (progress is null)
            return RedirectToAction(nameof(Dashboard));

        var currentNode = _storyService.LoadStory().FirstOrDefault(node => node.Id == progress.CurrentNodeId);
        if (currentNode is null)
            return RedirectToAction(nameof(Dashboard));

        return View(currentNode);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Choose(string nextNodeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
        var progress = await _db.StoryProgress.SingleOrDefaultAsync(item => item.UserId == userId);
        var nodes = _storyService.LoadStory();
        var currentNode = progress is null ? null : nodes.FirstOrDefault(node => node.Id == progress.CurrentNodeId);

        // Only accept a transition offered by the currently saved scene.
        if (currentNode is null || !currentNode.Choices.Any(choice => choice.NextNodeId == nextNodeId) ||
            !nodes.Any(node => node.Id == nextNodeId))
            return BadRequest("That story choice is not valid.");

        progress!.CurrentNodeId = nextNodeId;
        progress.UpdatedAtUtc = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult AllScenes() => View(_storyService.LoadStory());

    private async Task SaveProgressAsync(string nodeId)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;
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
