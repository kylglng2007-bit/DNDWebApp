using DNDWebApp.Services;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;
using NUnit.Framework;
using System.Text.Json;

namespace DNDWebApp.Tests;

[TestFixture]
public class StoryServiceTests
{
    private string _contentRoot = null!;

    [SetUp]
    public void SetUp()
    {
        _contentRoot = Path.Combine(Path.GetTempPath(), $"DNDWebApp.Tests-{Guid.NewGuid()}");
        Directory.CreateDirectory(_contentRoot);
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(_contentRoot))
            Directory.Delete(_contentRoot, recursive: true);
    }

    [Test]
    public void LoadStory_LoadsJsonFilesInFilenameOrderAndDeserializesCaseInsensitively()
    {
        var storiesFolder = Path.Combine(_contentRoot, "Data", "Stories");
        Directory.CreateDirectory(storiesFolder);
        File.WriteAllText(
            Path.Combine(storiesFolder, "B.json"),
            """[{"id":"second","title":"Second","narrativeText":"Second scene","choices":[]}]""");
        File.WriteAllText(
            Path.Combine(storiesFolder, "a.json"),
            """[{"id":"first","title":"First","narrativeText":"First scene","choices":[{"text":"Continue","nextNodeId":"second","hpChange":-1}]}]""");

        var service = new StoryService(CreateEnvironment());

        var nodes = service.LoadStory();

        Assert.That(nodes.Select(node => node.Id), Is.EqualTo(new[] { "first", "second" }));
        Assert.That(nodes[0].Title, Is.EqualTo("First"));
        Assert.That(nodes[0].NarrativeText, Is.EqualTo("First scene"));
        Assert.That(nodes[0].Choices, Has.Count.EqualTo(1));
        Assert.That(nodes[0].Choices[0].Text, Is.EqualTo("Continue"));
        Assert.That(nodes[0].Choices[0].NextNodeId, Is.EqualTo("second"));
        Assert.That(nodes[0].Choices[0].HpChange, Is.EqualTo(-1));
    }

    [Test]
    public void LoadStory_ReturnsEmptyListWhenStoriesDirectoryDoesNotExist()
    {
        var service = new StoryService(CreateEnvironment());

        var nodes = service.LoadStory();

        Assert.That(nodes, Is.Empty);
    }

    [Test]
    public void LoadStory_ThrowsWhenStoryJsonIsMalformed()
    {
        var storiesFolder = Path.Combine(_contentRoot, "Data", "Stories");
        Directory.CreateDirectory(storiesFolder);
        File.WriteAllText(Path.Combine(storiesFolder, "broken.json"), "[not valid json]");

        var service = new StoryService(CreateEnvironment());

        Assert.Throws<JsonException>(() => service.LoadStory());
    }

    private IWebHostEnvironment CreateEnvironment() =>
        new TestWebHostEnvironment
        {
            ContentRootPath = _contentRoot,
            WebRootPath = Path.Combine(_contentRoot, "wwwroot"),
            ContentRootFileProvider = new NullFileProvider(),
            WebRootFileProvider = new NullFileProvider(),
            EnvironmentName = "Testing",
            ApplicationName = nameof(StoryServiceTests)
        };

    private sealed class TestWebHostEnvironment : IWebHostEnvironment
    {
        public string ApplicationName { get; set; } = string.Empty;
        public IFileProvider ContentRootFileProvider { get; set; } = null!;
        public string ContentRootPath { get; set; } = string.Empty;
        public string EnvironmentName { get; set; } = string.Empty;
        public string WebRootPath { get; set; } = string.Empty;
        public IFileProvider WebRootFileProvider { get; set; } = null!;
    }
}
