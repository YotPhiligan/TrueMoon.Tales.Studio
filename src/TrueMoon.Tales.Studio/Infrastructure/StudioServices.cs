using TrueMoon.Alloy.Hosting;
using TrueMoon.Argentis.Styling;
using TrueMoon.Tales.Studio.Configuration;
using TrueMoon.Tales.Studio.Media;
using TrueMoon.Tales.Studio.Presentation.Scene;
using TrueMoon.Tales.Studio.Presentation.Shell;

namespace TrueMoon.Tales.Studio.Infrastructure;

internal static class StudioServices
{
    // Cobalt owns the services; StudioHttpClient owns its transport. The UI host owns factory-created views.
    public static IAppConfigurationContext UseStudioServices(this IAppConfigurationContext context, StudioUiPreferences? preferences = null)
    {
        ArgumentNullException.ThrowIfNull(context);
        return context.Services(services => services
            .Singleton<StudioHttpClient>()
            .Singleton<ISceneService>(resolver => resolver.Resolve<StudioHttpClient>())
            .Singleton<IFrameDecoder>(resolver => new FrameDecoder(resolver.Resolve<StudioOptions>().FfmpegPath))
            .Singleton<IPreviewMedia>(resolver => new FfmpegPreview(resolver.Resolve<StudioOptions>().FfmpegPath, resolver.Resolve<StudioHttpClient>()))
            .Singleton<SceneViewModel>()
            .Singleton<IViewStyle<SceneView>, SceneViewStyle>()
            .Singleton<IViewStyle<StudioTitleBar>, StudioTitleBarStyle>()
            .Singleton<IFactory<IStudioTitleBar, StudioTitleBarArguments>, StudioTitleBarFactory>()
            .ViewFactory<ISceneView>(resolver => new SceneViewFactory(resolver.Resolve<SceneViewModel>()!,
                resolver.Resolve<IViewStyle<SceneView>>()!, resolver.Resolve<IFactory<IStudioTitleBar, StudioTitleBarArguments>>()!,
                preferences: preferences)));
    }
}
