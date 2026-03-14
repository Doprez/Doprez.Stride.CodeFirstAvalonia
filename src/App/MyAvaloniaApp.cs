using Avalonia.Themes.Fluent;
using Stride.Avalonia;

namespace CodeFirstAvalonia.App;

public class MyAvaloniaApp : AvaloniaApp
{
    public override void Initialize()
    {
        Styles.Add(new FluentTheme());
    }
}
