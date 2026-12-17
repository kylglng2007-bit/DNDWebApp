namespace DNDWebApp.Models.StoryModels
{
    public class StoryNode
    {
        
        public string Id { get; set; }
        public string Title { get; set; }
        public string NarrativeText { get; set; }
        public List<StoryChoice> Choices { get; set; }
    }
}
