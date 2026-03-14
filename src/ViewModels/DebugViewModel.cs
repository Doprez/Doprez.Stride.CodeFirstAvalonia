using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using Stride.Engine;
using Stride.Games;

namespace CodeFirstAvalonia.ViewModels;

public partial class DebugViewModel : ObservableObject
{
    private readonly Game _game;
    private const int MaxHistorySize = 120;

    [ObservableProperty]
    private double _fps;

    [ObservableProperty]
    private double _frameTime;

    [ObservableProperty]
    private int _entityCount;

    [ObservableProperty]
    private long _memoryUsageMb;

    [ObservableProperty]
    private string _graphicsApi = string.Empty;

    [ObservableProperty]
    private string _resolution = string.Empty;

    [ObservableProperty]
    private TimeSpan _uptime;

    public ObservableCollection<double> FpsHistory { get; } = [];
    public ObservableCollection<double> MemoryHistory { get; } = [];

    public DebugViewModel(Game game)
    {
        _game = game;
        GraphicsApi = Stride.Graphics.GraphicsDevice.Platform.ToString();
    }

    public void Update()
    {
        var elapsed = _game.UpdateTime.Elapsed;
        FrameTime = elapsed.TotalMilliseconds;
        Fps = elapsed.TotalSeconds > 0 ? 1.0 / elapsed.TotalSeconds : 0;

        EntityCount = CountEntities(_game.SceneSystem.SceneInstance?.RootScene);

        MemoryUsageMb = GC.GetTotalMemory(false) / (1024 * 1024);

        var backBuffer = _game.GraphicsDevice.Presenter?.BackBuffer;
        if (backBuffer is not null)
        {
            Resolution = $"{backBuffer.Width}x{backBuffer.Height}";
        }

        Uptime = _game.UpdateTime.Total;

        AddToHistory(FpsHistory, Fps);
        AddToHistory(MemoryHistory, MemoryUsageMb);
    }

    private static void AddToHistory(ObservableCollection<double> history, double value)
    {
        history.Add(value);
        while (history.Count > MaxHistorySize)
        {
            history.RemoveAt(0);
        }
    }

    private static int CountEntities(Scene? scene)
    {
        if (scene is null) return 0;

        var count = scene.Entities.Count;
        foreach (var entity in scene.Entities)
        {
            count += CountChildEntities(entity);
        }
        return count;
    }

    private static int CountChildEntities(Entity entity)
    {
        var count = 0;
        var transform = entity.Transform;
        foreach (var child in transform.Children)
        {
            count++;
            count += CountChildEntities(child.Entity);
        }
        return count;
    }
}
