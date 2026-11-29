using TrueMoon.Alloy.Hosting;
using TrueMoon.Alloy.Runtime;
using TrueMoon.Argentis;
using TrueMoon.Argentis.Bindings;
using TrueMoon.Argentis.Views;
using TrueMoon.Argentis.Windows;
using TrueMoon.Tales.Studio.Configuration;
using TrueMoon.Tales.Studio.Presentation.Shell;
using TrueMoon.Tales.Studio.Presentation.Scene;

namespace TrueMoon.Tales.Studio.Presentation;

internal static class StudioPresentation
{
    public static IAppConfigurationContext UseStudioWindow(this IAppConfigurationContext context, StudioUiPreferences? preferences = null) =>
        context.UsePresentation(resolver =>
        {
            var scene = resolver.Resolve<IFactory<ISceneView>>()!.Create()!;
            var window = new Window<ISceneViewModel> { Title = SceneViewModel.DefaultWindowTitle, ClientSize = new(1280, 820),
                DataContext = scene.DataContext };
            window.Bind(Window.TitleProperty, window, static (ISceneViewModel model) => model.WindowTitle);
            ObserveSceneTheme(window);
            window.SetContent((View)scene);
            window.Closing += reason => Task.FromResult(scene.ConfirmClose(reason));
            preferences?.Attach(window, StudioUiWindow.Editor);
            return window;
        }, options => options.UseSkiaOpenGL().ConfigurePresenters(ConfigurePresenters).UseSilkWindow(window =>
        {
            window.Title = "TrueMoon · Tales Studio";
            window.Width = 1280;
            window.Height = 820;
            window.Appearance = new WindowAppearance { Decorated = false };
            window.UseSystemAccentBorder = true;
            window.TitleBarOverContent = true;
            window.ConfigureDefaultTitleBar = (title, content, requestClose) =>
            {
                var scene = (ISceneView)((Window)content).Child!;
                title.SetHeader((View)scene.CreateTitleBar(requestClose));
                if (preferences is not null) StudioUiPreferences.ApplyTheme(content, preferences.Current.Theme);
            };
            window.Chrome = new WindowChromeOptions { NativeDrag = true, NativeSnapLayouts = true, MinimumSize = new Size(880, 640) };
        }));

    internal static void ConfigurePresenters(UiPresenters presenters)
    {
        presenters.Register<SceneStrip>(static (strip, drawing) => strip.Paint(drawing));
        presenters.Register<StudioTitleBar.BrandMark>(static (brand, drawing) => brand.Paint(drawing));
    }

    internal static void ObserveSceneTheme(Window<ISceneViewModel> window)
    {
        void Synchronize()
        {
            if (window.DataContext?.ThemeChoice is { } choice)
                StudioUiPreferences.ApplyTheme(window, choice);
        }

        window.ObservePropertyChanged(window, (_, change) =>
        {
            if (change.PropertyName == nameof(ISceneViewModel.ThemeChoice)) Synchronize();
        }, Synchronize, UiSynchronization.AfterTreeChange);
    }
}
