using DNDWebApp.Models.StoryModels;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.Http.Json;
using System.Text.Json;

namespace DNDWebApp.Services
{
    public class StoryService // Load Story Nodes from json file
    {
        private readonly string _storiesFileFolder;
        public StoryService(IWebHostEnvironment env)
        {
            _storiesFileFolder = Path.Combine(env.ContentRootPath, "Data", "Stories");
        }
        
        public List<StoryNode> LoadStory()
        {
            var AllNodes = new List<StoryNode>();

            if (!Directory.Exists(_storiesFileFolder))
            {
                return AllNodes;
            }

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            foreach (var file in Directory.GetFiles(_storiesFileFolder, "*.json").OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase))
            {
                var json = File.ReadAllText(file);
                var nodes = JsonSerializer.Deserialize<List<StoryNode>>(json, options);
                if (nodes != null)
                {
                    AllNodes.AddRange(nodes);
                }

            }

            return AllNodes;
        }

    }
}
