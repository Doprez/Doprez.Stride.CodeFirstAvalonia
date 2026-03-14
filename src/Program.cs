using CodeFirstAvalonia.App;
using CodeFirstAvalonia.Components;
using CodeFirstAvalonia.ViewModels;
using CodeFirstAvalonia.Views;
using Stride.Avalonia;
using Stride.CommunityToolkit.Bepu;
using Stride.CommunityToolkit.Engine;
using Stride.CommunityToolkit.Rendering.Compositing;
using Stride.CommunityToolkit.Rendering.ProceduralModels;
using Stride.Core.Mathematics;
using Stride.Engine;
using Stride.Rendering.Compositing;

// Initialize Avalonia before running the game
AvaloniaApp.EnsureInitialized<MyAvaloniaApp>();

using var game = new Game();

game.Run(start: Start);

void Start(Scene rootScene)
{
    Stride.CommunityToolkit.Games.GameExtensions.SetMaxFPS(game, 60);
    Stride.CommunityToolkit.Games.GameExtensions.DisableVSync(game);

    // Set up graphics compositor WITHOUT post effects (R11G11B10_Float unsupported on Linux Vulkan)
    var graphicsCompositor = GraphicsCompositorHelper.CreateDefault(enablePostEffects: false);
    game.SceneSystem.GraphicsCompositor = graphicsCompositor;
    graphicsCompositor.AddUIStage();
//
    // Register the Avalonia game system
    if (!game.GameSystems.OfType<AvaloniaSystem>().Any())
        game.GameSystems.Add(new AvaloniaSystem(game.Services));

    // Append AvaloniaSceneRenderer to the graphics compositor
    // After AddUIStage(), Game is a SceneRendererCollection, not a SceneCameraRenderer
    if (graphicsCompositor.Game is SceneRendererCollection col
        && !col.Children.OfType<AvaloniaSceneRenderer>().Any())
    {
        col.Children.Add(new AvaloniaSceneRenderer());
    }

    // Camera, controller, light, and ground
    game.Add3DCamera();
    //game.Add3DCameraController();
    game.AddDirectionalLight();
    game.Add3DGround();

    // Capsule
    var capsule = game.Create3DPrimitive(PrimitiveModelType.Capsule);
    capsule.Transform.Position = new Vector3(0, 8, 0);
    capsule.Scene = rootScene;

    // Cube
    var cube = game.Create3DPrimitive(PrimitiveModelType.Cube, new() { Size = new Vector3(0.5f) });
    cube.Transform.Position = new Vector3(-2f, 5f, 0);
    cube.Scene = rootScene;

    // Sphere
    var sphere = game.Create3DPrimitive(PrimitiveModelType.Sphere);
    sphere.Transform.Position = new Vector3(2f, 6f, 0);
    sphere.Scene = rootScene;

    // Cylinder
    var cylinder = game.Create3DPrimitive(PrimitiveModelType.Cylinder);
    cylinder.Transform.Position = new Vector3(0, 10, 0);
    cylinder.Scene = rootScene;

    // Set up debug overlay (fullscreen, not in 3D world space)
    var debugViewModel = new DebugViewModel(game);
    var debugView = new DebugView { DataContext = debugViewModel };

    var debugEntity = new Entity("DebugOverlay")
    {
        new AvaloniaComponent
        {
            Page = new DefaultAvaloniaPage(debugView),
            IsFullScreen = true,
            ContinuousRedraw = true,
        },
        new DebugOverlayScript { ViewModel = debugViewModel }
    };
    debugEntity.Scene = rootScene;
}