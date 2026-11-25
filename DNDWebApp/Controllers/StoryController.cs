using Microsoft.AspNetCore.Mvc;
using DNDWebApp.Services;
using DNDWebApp.Models.StoryModels;

namespace DNDWebApp.Controllers
{
    public class StoryController : Controller
    {
        private readonly StoryService _storyService;

        public StoryController(StoryService storyService)
        {
            _storyService = storyService;
        }

        public IActionResult Index(string? nodeId = null)
        {
            List<StoryNode> StoryNodes = _storyService.LoadStory();

            if(StoryNodes.Count == 0)
            {
                return Content("No Story Found, Please Check Stories Directory.");
            }

            StoryNode? currentNode = string.IsNullOrWhiteSpace(nodeId) 
                ? StoryNodes[0] 
                : StoryNodes.FirstOrDefault(node => node.Id == nodeId) ?? StoryNodes[0];

            return View(currentNode);
        }

        public IActionResult AllScenes()
        {
            List<StoryNode> StoryNodes = _storyService.LoadStory();

            if (StoryNodes.Count == 0)
            {
                return Content("No Story Found, Please Check Stories Directory.");
            }

            return View(StoryNodes);

        }
    }
}
