# Doprez.Stride.CodeFirstAvalonia

A code-first example demonstrating how to integrate [Avalonia UI](https://avaloniaui.net/) into a [Stride](https://www.stride3d.net/) game to build an in-game debug overlay — no editor required.

## What It Does

This project creates a Stride 3D scene (with physics-enabled primitives like capsules, cubes, spheres, and cylinders) and renders a real-time debug panel on top of it using Avalonia. The debug overlay displays:

- **FPS** and **frame time**
- **FPS history** sparkline graph
- **Entity count** in the scene
- **Memory usage** with history sparkline graph
- **Graphics API** (Vulkan)
- **Resolution** and **uptime**

The overlay updates at a configurable interval (default 0.25s) and uses the MVVM pattern with [CommunityToolkit.Mvvm](https://learn.microsoft.com/en-us/dotnet/communitytoolkit/mvvm/).

## Key Libraries

| Package | Purpose |
|---|---|
| [Stride.Engine](https://www.nuget.org/packages/Stride.Engine) | 3D game engine |
| [Doprez.Stride.Avalonia](https://www.nuget.org/packages/Doprez.Stride.Avalonia) | Avalonia integration for Stride |
| [Stride.CommunityToolkit](https://www.nuget.org/packages/Stride.CommunityToolkit) | Helpers for code-first Stride development |
| [Stride.CommunityToolkit.Bepu](https://www.nuget.org/packages/Stride.CommunityToolkit.Bepu) | Bepu physics integration |
| [Avalonia.Themes.Fluent](https://www.nuget.org/packages/Avalonia.Themes.Fluent) | Fluent theme for the UI |
| [CommunityToolkit.Mvvm](https://www.nuget.org/packages/CommunityToolkit.Mvvm) | MVVM source generators and helpers |

## Project Structure

- **Program.cs** — Entry point; initializes Avalonia, sets up the Stride game scene, and wires up the debug overlay.
- **App/MyAvaloniaApp.cs** — Custom Avalonia application with the Fluent theme.
- **ViewModels/DebugViewModel.cs** — Collects runtime stats (FPS, memory, entity count, etc.) from the game.
- **Views/DebugView.axaml** — Avalonia XAML layout for the debug panel.
- **Views/SparklineControl.cs** — Custom Avalonia control that renders a sparkline chart with hover tooltips.
- **Components/DebugOverlayScript.cs** — Stride `SyncScript` that drives periodic updates to the view model.

## Running

```bash
dotnet run --project src/CodeFirstAvalonia.csproj
```

Targets **.NET 10** and uses the **Vulkan** graphics backend.
