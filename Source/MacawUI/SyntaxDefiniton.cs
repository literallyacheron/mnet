// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
using SkiaSharp;
namespace MNET.Cockatiel.Core.MacawUI
{
    public record UIComponent(UIElement Type, Style Style, string Identifier)
    {
        public Action? OnClick { get; init; }
        public List<Animation> Animations { get; } = new();
        public int PosX { get; init; }
        public int PosY { get; init; }
    };
    public enum UIElement
    {
        Button,
        Input,
        Text,
        Title,
        Heading,
        Grid,
        Display,
        ListDisplay,
        GridListDisplay,
        SideBar,
        ToolBar,
        ActionBar,
        EffectEmitter,
        Effect,
        Animation,
        Seperator,
        Rectangle,
        Border,
        Vector,
        PolygonShape,
        ThreeDElementDisplay,
        MediaDisplay,
        InlineHTMLDisplay
    }
    public enum MacawNonSolid
    {
        LinearGradient,
        RadialGradient,
        Glass
    }
    public enum UIEffect
    {
        None,
        DropShadow,
        InnerShadow,
        Glow,
        Light,
        Shine,
        Transform,
        ShapeTransform,
        ContentTransform
    }
    public enum ContentPlacement { Left, Center, Right }
    public enum ContentAlignment { Top, Center, Bottom }

    public static class ContentExtensions
    {
        public static (float X, SKTextAlign Align) GetX(this ContentPlacement placement, SKRect a) =>
            placement switch
            {
                ContentPlacement.Left => (a.Left, SKTextAlign.Left),
                ContentPlacement.Center => (a.MidX, SKTextAlign.Center),
                ContentPlacement.Right => (a.Right, SKTextAlign.Right),
                _ => throw new ArgumentOutOfRangeException(nameof(placement))
            };

        public static float GetY(this ContentAlignment alignment, SKRect a, SKFont f) =>
            alignment switch
            {
                ContentAlignment.Top => a.Top - f.Metrics.Ascent,
                ContentAlignment.Center => a.MidY - (f.Metrics.Ascent + f.Metrics.Descent) / 2,
                ContentAlignment.Bottom => a.Bottom - f.Metrics.Descent,
                _ => throw new ArgumentOutOfRangeException(nameof(alignment))
            };
    }


    public class DefaultStyle
    {
        public static readonly Style Button = new()
        {
            BackgroundColor = new UIColour(MacawColour.Blue),
            ForegroundColor = new UIColour(MacawColour.White),
            CornerRadius = 8,
            PaddingHorizontal = 16,
            PaddingVertical = 8,
            Border = new Border { BorderColour = new UIColour(MacawColour.DarkGray), BorderWidth = 2 }
        };

        public static readonly Style Text = new()
        {
            ForegroundColor = new UIColour(MacawColour.White)
        };
    }
    public enum MacawColour
    {
        None,
        Grey,
        DarkGray,
        White,
        Black,
        Blue,
        DarkBlue,
        Aqua,
        DarkAqua,
        Cyan,
        DarkCyan,
        Red,
        DarkRed,
        Cherry,
        DarkCherry,
        Green,
        DarkGreen,
        Lime,
        DarkLime,
        Purple,
        DarkPurple,
        Violet,
        DarkViolet,
        Pink,
        DarkPink,
        Magenta,
        DarkMagenta,
        Orange,
        DarkOrange,
        Sunset,
        DarkSunset,
        Yellow,
        DarkYellow,
        Highlighter,
        DarkHighlighter,
        Brown,
        DarkBrown,
        Maroon,
        DarkMaroon
    }

    public enum Unit
    {
        vw,
        vh,
        fr,
        av,
        px,
        pct,
        rel
    }

    public record Button : UIComponent
    {
        public Button(Style? Style = null, string Identifier = "")
            : base(UIElement.Button, Style ?? DefaultStyle.Button, Identifier) { }
    }
    public record Text : UIComponent
    {
        public Text(Style? Style = null, string Identifier = "")
            : base(UIElement.Text, Style ?? DefaultStyle.Text, Identifier) { }
    }
    public record Title : UIComponent
    {
        public Title(Style? Style = null, string Identifier = "")
            : base(UIElement.Title, Style ?? DefaultStyle.Text, Identifier) { }
    }

    public record Seperator : UIComponent
    {
        public Seperator(Style? Style = null, string Identifier = "")
            : base(UIElement.Seperator, Style ?? DefaultStyle.Text, Identifier) { }
    }
}
