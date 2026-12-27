// COPYRIGHT (c) Modifine, 2026
using Silk.NET.Core;
using Silk.NET.Input;
using Silk.NET.Maths;
using Silk.NET.Windowing;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Reflection;
using System.Reflection.Metadata;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace MNET.Cockatiel.Core.MacawUI
{
    public class DrawUI
    {
        public GRContext Context = null!;
        public GRBackendRenderTarget Target = null!;
        public SKSurface Surface = null!;
        static bool MouseIsDown;
        public static Style ApplyAnimations(UIComponent Component, SKRect Bounds)
        {
            var style = Component.Style;
            bool over = Bounds.Contains(MousePos);

            foreach (var a in Component.Animations)
            {
                bool active = a.Property switch
                {
                    AnimationProperty.Hover => over,
                    AnimationProperty.MouseDown => over && MouseIsDown,
                    _ => true
                };
                if (active) style = a.Change(style);
            }
            return style;
        }
        public float Vw(IWindow Window)
        {
            float SizeX = WindowFramebufferSize(Window).X;
            float Vw = SizeX / 100f;
            return Vw;
        }
        public float Vh(IWindow Window)
        {
            float SizeY = WindowFramebufferSize(Window).Y;
            float Vh = SizeY / 100f;
            return Vh;
        }
        public float Rem(IWindow Window)
        {
            float SizeX = WindowFramebufferSize(Window).X;
            float SizeY = WindowFramebufferSize(Window).Y;
            float Rem = 16f * SizeY / SizeX;
            return Rem;
        }
        public static (SKRoundRect RoundRect, SKRect Rect) PaddedRect(float x, float y, string? text, SKFont font, float? padX, float? padY, float CornerRadius)
        {
            float textWidth = (float?)font.MeasureText((string?)text ?? "") ?? 0f;
            var m = font.Metrics;
            float textHeight = m.Descent - m.Ascent;

            var temprect = SKRect.Create(x, y, textWidth + 2 * (padX ?? 0f), textHeight + 2 * (padY ?? 0f));
            return (new SKRoundRect(temprect, (float?)CornerRadius ?? 0f), temprect);
        }

        public static SKRect ButtonRect = default;
        public static readonly List<(SKRect Box, Action OnClick)> HitBoxes = new();
        static SKPoint MousePos = new(-1, -1);
        static float Delta;
        static readonly Dictionary<UIComponent, float> Hover = new(ReferenceEqualityComparer.Instance);

        static float HoverAmount(UIComponent component, SKRect box, float speed = 14)
        {
            Hover.TryGetValue(component, out float t);
            float target = box.Contains(MousePos) ? 1 : 0;
            t += Math.Clamp(target - t, -Delta * speed, Delta * speed);
            return Hover[component] = t;
        }

        static SKColor Mix(SKColor a, SKColor b, float t) => new(
            (byte)(a.Red + (b.Red - a.Red) * t),
            (byte)(a.Green + (b.Green - a.Green) * t),
            (byte)(a.Blue + (b.Blue - a.Blue) * t),
            a.Alpha);
        public virtual void DrawComponent(MacawUI UI, UIComponent component, float PosX, float PosY, float Width, float Height, UIPadding Padding, Display Display, GridListDisplay GridListDisplay)
        {
            var Canvas = UI.Canvas;
            var Style = ApplyAnimations(component, SKRect.Create(PosX, PosY, Width, Height));
            using var ForegroundPainter = new SKPaint { Color = Style.ForegroundColor.Value, IsAntialias = true };
            using var LinePainter = new SKPaint { Color = Style.ForegroundColor.Value, IsAntialias = true, StrokeWidth = component.Style.Border.BorderWidth };
            using var BackgroundPainter = new SKPaint { Color = Style.BackgroundColor.Value, IsAntialias = true };
            using var Border = new SKPaint() { Color = Style.Border.BorderColour.Value, IsAntialias = true, StrokeWidth = component.Style.Border.BorderWidth, Style = SKPaintStyle.Stroke };
            using var Font = new SKFont { Typeface = Style.FontFamily.Typeface, Size = component.Style.FontSize.SizePX };
            switch (component.Type)
            {
                case UIElement.Button:
                    {
                        var fit = PaddedRect(PosX, PosY, Style.Content, Font,
                            Style.PaddingHorizontal, Style.PaddingVertical, 0).Rect;

                        ButtonRect = SKRect.Create(PosX, PosY,
                            Width > 0 ? Width : fit.Width,
                            Height > 0 ? Height : fit.Height);
                        Canvas.DrawRoundRect(ButtonRect, Style.CornerRadius, Style.CornerRadius, BackgroundPainter);

                        if (Style.Border.BorderWidth > 0 && Style.Border.BorderColour.Value.Alpha > 0)
                            Canvas.DrawRoundRect(ButtonRect, Style.CornerRadius, Style.CornerRadius, Border);

                        var inner = SKRect.Inflate(ButtonRect, -Style.PaddingHorizontal, -Style.PaddingVertical);
                        var (x, align) = Style.ContentPlacement.GetX(inner);
                        float y = Style.ContentAlignment.GetY(inner, Font);
                        Canvas.DrawText(Style.Content, x, y, align, Font, ForegroundPainter);
                        if (component.OnClick != null)
                            HitBoxes.Add((ButtonRect, component.OnClick));

                        if (Style.Border.BorderWidth > 0 && Style.Border.BorderColour.Value.Alpha > 0)
                        {
                            switch (Style.Border.BorderType)
                            {
                                case BorderType.Outset:
                                    UIValues.Outset(Canvas, ButtonRect, Style);
                                    break;
                                case BorderType.Inset:
                                    UIValues.Inset(Canvas, ButtonRect, Style);
                                    break;
                                default:
                                    Canvas.DrawRoundRect(ButtonRect, Style.CornerRadius, Style.CornerRadius, Border);
                                    break;
                            }
                        }
                    }
                    break;
                case UIElement.Text:
                    {
                        var style = component.Style;
                        var Area = SKRect.Create(PosX, PosY, Width, Height);

                        if (style.Border.BorderWidth > 0 && style.Border.BorderColour.Value.Alpha > 0)
                            Canvas.DrawRoundRect(Area, style.CornerRadius, style.CornerRadius, Border);

                        var (textX, align) = style.ContentPlacement.GetX(Area);
                        float textY = style.ContentAlignment.GetY(Area, Font);
                        Canvas.DrawText(style.Content, textX, textY, align, Font, ForegroundPainter);
                        break;
                    }
                case UIElement.Title:
                    var tstyle = component.Style;
                    var tArea = SKRect.Create(PosX, PosY, Width + 75, Height + 75);

                    if (tstyle.Border.BorderWidth > 0 && tstyle.Border.BorderColour.Value.Alpha > 0)
                        Canvas.DrawRoundRect(tArea, tstyle.CornerRadius, tstyle.CornerRadius, Border);

                    var (titleX, talign) = tstyle.ContentPlacement.GetX(tArea);
                    float titleY = tstyle.ContentAlignment.GetY(tArea, Font);
                    Canvas.DrawText(tstyle.Content, titleX, titleY, talign, Font, ForegroundPainter);
                    break;

                case UIElement.Seperator:
                    var SepStyle = component.Style;
                    var SepRect = SKRect.Create(PosX, PosY, Width, Height = 0);
                    if (SepStyle.Border.BorderWidth > 0 && SepStyle.Border.BorderColour.Value.Alpha > 0)
                        Canvas.DrawRoundRect(SepRect, SepStyle.CornerRadius, SepStyle.CornerRadius, Border);
                    Canvas.DrawRoundRect(new SKRoundRect(SepRect, component.Style.CornerRadius), LinePainter);
                    break;

                case UIElement.GridListDisplay:
                    break;

                case UIElement.Effect:
                    var EffArea = SKRect.Create(PosX, PosY, Width, Height);
                    break;
            }
        }
        public void DrawComponent(MacawUI UI, UIComponent UIComponent) =>
        DrawComponent(UI, UIComponent, UIComponent.PosX, UIComponent.PosY, UIComponent.Style.Width, UIComponent.Style.Height, new UIPadding(UIComponent.Style.PaddingVertical, UIComponent.Style.PaddingHorizontal), null!, null!);

        public static SKCanvas Canvas = null!;
        public static void DrawWindow(string Title, int Width, int Height, Action<MacawUI> Draw, UIColour? Background = null, WindowIco? Icon = null)
        {
            IInputContext Input = null!;
            var DrawWindowOptions = WindowOptions.Default;
            DrawWindowOptions.Title = Title;
            DrawWindowOptions.PreferredStencilBufferBits = 8;
            DrawWindowOptions.Size = new Vector2D<int>(Width, Height);
            using var DrawWindow = Window.Create(DrawWindowOptions);
            GRContext context = null!;
            GRBackendRenderTarget target = null!;
            SKSurface surface = null!;
            DrawWindow.Load += () =>
            {
                if (Icon != null)
                {
                    var WindowIcon = Icon.Ico;
                    DrawWindow.SetWindowIcon(ref WindowIcon);
                }
                var gl = GRGlInterface.Create(name =>
                    DrawWindow.GLContext!.TryGetProcAddress(name, out var address) ? address : 0);
                context = GRContext.CreateGl(gl);
                CreateSurface();

                Input = DrawWindow.CreateInput();
                foreach (var Mouse in Input.Mice)
                {
                    Mouse.MouseMove += (M, P) => MousePos = new SKPoint(
                        P.X * DrawWindow.FramebufferSize.X / DrawWindow.Size.X,
                        P.Y * DrawWindow.FramebufferSize.Y / DrawWindow.Size.Y);
                    Mouse.MouseDown += (M, Which) =>
                    {
                        MouseIsDown = true;
                        if (Which != MouseButton.Left) return;
                        float PosX = M.Position.X * DrawWindow.FramebufferSize.X / DrawWindow.Size.X;
                        float PosY = M.Position.Y * DrawWindow.FramebufferSize.Y / DrawWindow.Size.Y;
                        float Scale = DrawWindow.FramebufferSize.X / (float)DrawWindow.Size.X;
                        var hit = HitBoxes.LastOrDefault(h => h.Box.Contains(PosX, PosY));
                        hit.OnClick?.Invoke();
                    };
                    Mouse.MouseUp += (M, Which) => MouseIsDown = false;
                }
            };
            DrawWindow.FramebufferResize += size =>
            {
                if (size.X > 0 && size.Y > 0) CreateSurface();
            };
            void CreateSurface()
            {
                surface?.Dispose();
                target?.Dispose();

                var size = DrawWindow.FramebufferSize;
                target = new GRBackendRenderTarget(size.X, size.Y, 0, 8,
                    new GRGlFramebufferInfo(0, 0x8058));
                surface = SKSurface.Create(context, target,
                    GRSurfaceOrigin.BottomLeft, SKColorType.Rgba8888);
                Canvas = surface.Canvas;
            }
            DrawWindow.Render += delta =>
            {
                Delta = (float)delta;
                HitBoxes.Clear();
                surface.Canvas.Clear(Background?.Value ?? SKColors.Black);
                Draw(new MacawUI { Canvas = Canvas });
                context.Flush();
            };
            DrawWindow.Run();
        }

        public Vector2D<int> WindowFramebufferSize(IWindow Window)
        {
            var Size = Window.FramebufferSize;
            return Size;
        }

        [Obsolete("Deprecated. Use Display.Draw().")]
        public void DrawGroup(MacawUI MacawUI,
            IReadOnlyList<(UIComponent Component, float Width, float Height)> children, int Height, int Width, bool Row, float Gap,
            UIPadding padding, Display display, Style DStyle)
        {
            var Area = SKRect.Create(display.DPosX, display.DPosY, Width, Height);

            float total = children.Sum(c => Row ? c.Width : c.Height)
              + Gap * Math.Max(0, children.Count - 1);
            float fx = DStyle.ContentPlacement switch
            {
                ContentPlacement.Left => 0f,
                ContentPlacement.Right => 1f,
                _ => 0.5f
            };
            float fy = DStyle.ContentAlignment switch
            {
                ContentAlignment.Top => 0f,
                ContentAlignment.Bottom => 1f,
                _ => 0.5f
            };

            float pos = Row ? Area.Left + (Area.Width - total) * fx
                            : Area.Top + (Area.Height - total) * fy;

            foreach (var (component, width, height) in children)
            {
                float x = Row ? pos : Area.Left + (Area.Width - width) * fx;
                float y = Row ? Area.Top + (Area.Height - height) * fy : pos;

                DrawComponent(MacawUI, component, x, y, width, height, padding, display, null!);
                pos += (Row ? width : height) + Gap;
            }
        }
    }
}
