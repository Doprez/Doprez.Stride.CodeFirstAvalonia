using CodeFirstAvalonia.ViewModels;
using Stride.Engine;

namespace CodeFirstAvalonia.Components;

public class DebugOverlayScript : SyncScript
{
    public DebugViewModel? ViewModel { get; set; }

    /// <summary>
    /// Interval in seconds between debug info updates. 0 means every frame.
    /// </summary>
    public float UpdateInterval { get; set; } = 0.25f;

    private float _timeSinceLastUpdate;

    public override void Start() { }

    public override void Update()
    {
        _timeSinceLastUpdate += (float)Game.UpdateTime.Elapsed.TotalSeconds;

        if (UpdateInterval <= 0 || _timeSinceLastUpdate >= UpdateInterval)
        {
            _timeSinceLastUpdate = 0;
            ViewModel?.Update();
        }
    }
}
