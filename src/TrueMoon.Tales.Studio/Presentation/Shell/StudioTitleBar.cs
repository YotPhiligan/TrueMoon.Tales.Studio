using TrueMoon;
using TrueMoon.Argentis;
using TrueMoon.Argentis.Layout;
using TrueMoon.Argentis.Menus;
using TrueMoon.Argentis.Painting;
using TrueMoon.Argentis.Styling;
using TrueMoon.Argentis.Views;
using TrueMoon.Argentis.Windows;
using TrueMoon.Tales.Studio.Presentation;
using TrueMoon.Tales.Studio.Presentation.Scene;

namespace TrueMoon.Tales.Studio.Presentation.Shell;

internal sealed record StudioTitleBarArguments(ISceneViewModel Model, OverlayHost Overlays, StudioCommands Commands);

internal interface IStudioTitleBar : IView<ISceneViewModel>
{
    bool MenuExpanded { get; }
}

internal sealed class StudioTitleBarFactory(IViewStyle<StudioTitleBar> style) : IFactory<IStudioTitleBar, StudioTitleBarArguments>
{
    public IStudioTitleBar Create(StudioTitleBarArguments arguments) => ViewCreation.Prepare(new StudioTitleBar(arguments), style);
}

internal sealed class StudioTitleBar : View<ISceneViewModel>, IStudioTitleBar, IWindowHeaderActivity
{
    public bool MenuExpanded => Child is not null && this.Menu.IsExpanded;
    public bool KeepsTitleBarActive => Child is not null && (this.Menu.IsExpanded || this.Menu.IsMenuOpen);

    public StudioTitleBar(StudioTitleBarArguments arguments)
    {
        var commands = arguments.Commands;
        Content(arguments.Model, ui => ui.Adopt(new HeaderLayout(
            ui.Adopt(new BrandMark()).Named("Brand").Element,
            ui.MenuBar(arguments.Overlays,
            [
                new("file", "Файл", [commands.Describe(StudioCommand.Reload), commands.Describe(StudioCommand.Save), commands.Describe(StudioCommand.Close)]),
                new("edit", "Правка", [commands.Describe(StudioCommand.Save), commands.Describe(StudioCommand.Cancel),
                    commands.Describe(StudioCommand.SetStart), commands.Describe(StudioCommand.SetEnd)]),
                new("view", "Вид", [commands.Describe(StudioCommand.Navigation), commands.Describe(StudioCommand.Inspector),
                    commands.Describe(StudioCommand.Timeline), commands.Describe(StudioCommand.WideTimeline), commands.Describe(StudioCommand.FocusPreview),
                    commands.Describe(StudioCommand.ResetLayout), commands.Describe(StudioCommand.Theme)]),
                new("clip", "Клип", [commands.Describe(StudioCommand.PlayPause), commands.Describe(StudioCommand.ReturnToClip), commands.Describe(StudioCommand.End),
                    commands.Describe(StudioCommand.Previous), commands.Describe(StudioCommand.Next)])
            ]).Named("Menu").Element,
            ui.Text().Bind(Text.ValueProperty, model => model.HeaderTitle)
                .Bind(UiProperties.AccessibleName, model => model.HeaderTitle).Named("Caption").Element,
            ui.IconButton(UiSymbol.Preview, "К началу монтажного клипа · Home")
                .WithCommand(commands[StudioCommand.ReturnToClip]).Named("Back").Element,
            ui.IconButton(UiSymbol.Save, "Сохранить обрезку · Ctrl+S")
                .WithCommand(commands[StudioCommand.Save]).Named("Save").Element)).Element);
    }

    internal sealed class BrandMark : Element
    {
        public BrandMark() { WindowRegion = WindowRegionRole.Caption; AccessibleName = "TrueMoon Tales Studio"; }
        protected override Size MeasureCore(Size available, ITextLayoutService text) => new(28, 32);
        internal void Paint(IDrawingContext context) =>
            UiSymbols.Draw(context, UiSymbol.TrueMoon, new(Bounds.X + 4, Bounds.Y + (Bounds.Height - 20) / 2, 20, 20), Foreground);
    }

    private sealed class HeaderLayout : ElementList
    {
        public HeaderLayout(params Element[] elements) { WindowRegion = WindowRegionRole.Caption; foreach (var element in elements) Add(element); }
        protected override Size MeasureCore(Size available, ITextLayoutService text)
        { foreach (var element in Children) element.Measure(available, text); return new(540, 36); }
        protected override void ArrangeCore(Rect area)
        {
            var actions = Math.Min(64, area.Width);
            var brand = Math.Min(28, Math.Max(0, area.Width - actions));
            var menus = Math.Min(Children[1].DesiredSize.Width, Math.Max(0, area.Width - actions - brand));
            Children[0].Arrange(new(area.X, area.Y, brand, area.Height));
            Children[1].Arrange(new(area.X + brand, area.Y + (area.Height - 32) / 2, menus, 32));
            var captionX = area.X + brand + menus + 12;
            Children[2].Arrange(new(captionX, area.Y + (area.Height - 16) / 2,
                Math.Max(0, area.Width - brand - menus - actions - 24), 20));
            for (var i = 0; i < 2; i++) Children[i + 3].Arrange(new(area.X + area.Width - actions + i * actions / 2, area.Y + (area.Height - 32) / 2, actions / 2, 32));
        }
    }
}

internal sealed class StudioTitleBarStyle : IViewStyle<StudioTitleBar>
{
    public void Configure(IViewStyleBuilder<StudioTitleBar> styles)
    {
        styles.Root().Set(UiProperties.WindowRegion, WindowRegionRole.Caption);
        styles.Part(view => view.Brand).Foreground(theme => theme.Accent);
        styles.Part(view => view.Caption).FontSize(14);
        styles.Part(view => view.Save).BorderWidth(0);
        styles.Part(view => view.Back).BorderWidth(0);
    }
}
