// COPYRIGHT (c) Modifine, 2026
// MPL 2.0 AND BSD 3-Clause
using Silk.NET.Core;
using Silk.NET.Windowing;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MNET.Cockatiel.Core.MacawUI
{
    public class UIColour
    {
        public SKColor Value { get; }

        public UIColour(string hex) => Value = SKColor.Parse(hex);

        public UIColour(MacawColour Colour) => Value = SKColor.Parse(Colour switch
        {
            MacawColour.None => "00000000",
            MacawColour.Grey => "808080",
            MacawColour.DarkGray => "505050",
            MacawColour.White => "FFFFFF",
            MacawColour.Black => "000000",
            MacawColour.Blue => "1E6FE0",
            MacawColour.DarkBlue => "0B3A80",
            MacawColour.Aqua => "33D6C0",
            MacawColour.DarkAqua => "167D70",
            MacawColour.Cyan => "00D5FF",
            MacawColour.DarkCyan => "007A94",
            MacawColour.Red => "E53935",
            MacawColour.DarkRed => "8B0000",
            MacawColour.Cherry => "D2042D",
            MacawColour.DarkCherry => "790323",
            MacawColour.Green => "2EAD4B",
            MacawColour.DarkGreen => "14592A",
            MacawColour.Lime => "A4E22B",
            MacawColour.DarkLime => "5F8714",
            MacawColour.Purple => "8E24AA",
            MacawColour.DarkPurple => "4A126B",
            MacawColour.Violet => "7F5AF0",
            MacawColour.DarkViolet => "4B2FA6",
            MacawColour.Pink => "FF7EB6",
            MacawColour.DarkPink => "C2447A",
            MacawColour.Magenta => "FF00CC",
            MacawColour.DarkMagenta => "8B0070",
            MacawColour.Orange => "FF8C1A",
            MacawColour.DarkOrange => "B35900",
            MacawColour.Sunset => "FA7268",
            MacawColour.DarkSunset => "B0443C",
            MacawColour.Yellow => "FFD600",
            MacawColour.DarkYellow => "A38900",
            MacawColour.Highlighter => "EEFF41",
            MacawColour.DarkHighlighter => "AEBB1F",
            MacawColour.Brown => "8D5A34",
            MacawColour.DarkBrown => "51321C",
            MacawColour.Maroon => "800000",
            MacawColour.DarkMaroon => "4A0000",
            _ => throw new ArgumentOutOfRangeException(nameof(Colour))
        });
    }

    public class NonSolidUI
    {
        public SKShader Value { get; }

    }

    public class Effect
    {
        public SKPaint EffectValue = new();
        public float AreaWidth = 0;
        public float AreaHeight = 0;

        public class EffectEmitter(UIComponent Component)
        {
            public UIComponent component = Component;
            public float EIntensity = 1;
        }
    }

    public class FontFamily
    {
        public SKTypeface Typeface { get; }
        private FontFamily(SKTypeface typeface) => Typeface = typeface;

        public static FontFamily FromName(string name) =>
            new(SKTypeface.FromFamilyName(name));

        public static FontFamily FromFile(string path) =>
            new(SKTypeface.FromFile(path)
                ?? throw new FileNotFoundException("[MNET] Error : [Cockatiel.Core] MacawUI.ElementDefinition could not load font", path));
    }

    public class FontSize
    {
        public float SizePX { get; }
        public FontSize(float Size)
        {
            SizePX = Size;
        }
    }

    public class UIPadding
    {
        public float PaddingHoriz = 0;
        public float PaddingVert = 0;
        public UIPadding(float Padding)
        {
            PaddingHoriz = Padding;
            PaddingVert = Padding;
        }
        public UIPadding(float PaddingVertical, float PaddingHorizontal)
        {
            PaddingHoriz = PaddingHorizontal;
            PaddingVert = PaddingVertical;
        }
    }
    public enum BorderType
    {
        Outset,
        Inset,
        Solid
    }
    public class Border()
    {
        public float BorderWidth { get; init; }
        public UIColour BorderColour { get; init; } = new UIColour(MacawColour.DarkGray);
        public BorderType BorderType { get; init; } = BorderType.Solid;
    }
    public class NonSolidBackground()
    {

    }
    public record Style
    {
        public UIColour ForegroundColor { get; init; } = new UIColour(MacawColour.Black);
        public UIColour BackgroundColor { get; init; } = new UIColour(MacawColour.White);
        public FontFamily FontFamily { get; init; } = FontFamily.FromName("Segoe UI");
        public FontSize FontSize { get; init; } = new FontSize(14f);
        public string Content { get; init; } = "";
        public float CornerRadius { get; init; } = 0f;
        public float PaddingHorizontal { get; init; } = 0f;
        public float PaddingVertical { get; init; } = 0f;
        public float Height { get; init; }
        public float Width { get; init; }
        public float MarginTop { get; init; } = 5f;
        public float MarginLeft { get; init; } = 5f;
        public float MarginBottom { get; init; } = 0f;
        public float MarginRight { get; init; } = 5f;
        public ContentPlacement ContentPlacement { get; init; } = ContentPlacement.Center;
        public ContentAlignment ContentAlignment { get; init; } = ContentAlignment.Center;
        public Border Border { get; init; } = new();
    }

    public class MacawUI : DrawUI
    {
        public float DPosX, DPosY, DWidth, DHeight;
        public UIPadding Padding = default!;
        public new SKCanvas Canvas = DrawUI.Canvas;
        public void Draw(UIComponent component, float PosX, float PosY, int Width, int Height)
        {
            (DPosX, DPosY, DWidth, DHeight) = (PosX, PosY, Width, Height);
            DrawComponent(this, component, PosX, PosY, Width, Height, null!, null!, null!);
        }
    }

    public class WindowIco
    {
        public readonly RawImage Ico;
        public WindowIco(string FilePath)
        {
            if (!File.Exists(FilePath)) { throw new FileNotFoundException("[MNET] Error : [Cockatiel.Core] MacawUI.ElementDefiniton was not able to load IcoFile from FilePath in WindowIco()."); }
            using var IcoFile = SKBitmap.Decode(FilePath);
            using var RGBABitmap = new SKBitmap(IcoFile.Width, IcoFile.Height, SKColorType.Rgba8888, SKAlphaType.Unpremul);
            IcoFile.CopyTo(RGBABitmap);
            var _IcoRaw = new RawImage(RGBABitmap.Width, RGBABitmap.Height, RGBABitmap.Bytes);
            Ico = _IcoRaw;
        }
    }

    public enum AnimationProperty
    {
        Always,
        Hover,
        MouseDown
    }
    public record Animation(AnimationProperty Property, Func<Style, Style> Change);
    public class GridListDisplay : DrawUI
    {
        public float DPosX, DPosY, DWidth, DHeight;
        public float ColumnCount;
        public float Gap = 8;
        public Style Style = new();
        public UIPadding Padding = default!;
        public List<UIComponent> Children { get; } = new();
        public ContentPlacement HorizontalPlacement = ContentPlacement.Left;
        public ContentAlignment VerticalAlignment = ContentAlignment.Top;
        public void Child(UIComponent component) => Children.Add(component);

        static (float W, float H) Measure(Style s)
        {
            using var font = new SKFont { Typeface = s.FontFamily.Typeface, Size = s.FontSize.SizePX };
            var fit = PaddedRect(0, 0, s.Content, font, s.PaddingHorizontal, s.PaddingVertical, 0).Rect;
            return (s.Width > 0 ? s.Width : fit.Width, s.Height > 0 ? s.Height : fit.Height);
        }

        public void Draw(MacawUI MacawUI, float PosX, float PosY, int Width, int Height)
        {
            float fx = (int)HorizontalPlacement / 2f;
            float fy = (int)VerticalAlignment / 2f;

            float total = Gap * Math.Max(0, Children.Count - 1);
            foreach (var c in Children)
            {
                var s = c.Style;
                var (w, h) = Measure(s);
                total = s.MarginLeft + w + s.MarginRight;
            }

            float cursor = PosX + (Width - total) * fx;

            foreach (var c in Children)
            {
                var s = c.Style;
                var (w, h) = Measure(s);

                cursor = s.MarginLeft;

                float x = PosX + s.MarginLeft + (Width - w - s.MarginLeft - s.MarginRight) * fx;
                float y = PosY + s.MarginTop + (Height - h - s.MarginTop - s.MarginBottom) * fy;

                DrawComponent(MacawUI, c, x, y, w, h, null!, null!, this);

                cursor += h + s.MarginBottom;
                cursor += Gap;
            }
        }
    }
    public class Display : DrawUI
    {
        public float DPosX, DPosY, DWidth, DHeight;
        public bool Row;
        public float Gap = 8;
        public Style Style = new();
        public UIPadding Padding = default!;
        public List<UIComponent> Children { get; } = new();
        public ContentPlacement HorizontalPlacement = ContentPlacement.Left;
        public ContentAlignment VerticalAlignment = ContentAlignment.Top;
        public void Child(UIComponent component) => Children.Add(component);

        static (float W, float H) Measure(Style s)
        {
            using var font = new SKFont { Typeface = s.FontFamily.Typeface, Size = s.FontSize.SizePX };
            var fit = PaddedRect(0, 0, s.Content, font, s.PaddingHorizontal, s.PaddingVertical, 0).Rect;
            return (s.Width > 0 ? s.Width : fit.Width, s.Height > 0 ? s.Height : fit.Height);
        }

        public void Draw(MacawUI MacawUI, float PosX, float PosY, int Width, int Height)
        {
            float fx = (int)HorizontalPlacement / 2f;
            float fy = (int)VerticalAlignment / 2f;

            float total = Gap * Math.Max(0, Children.Count - 1);
            foreach (var c in Children)
            {
                var s = c.Style;
                var (w, h) = Measure(s);
                total += Row ? s.MarginLeft + w + s.MarginRight
                             : s.MarginTop + h + s.MarginBottom;
            }

            float cursor = Row ? PosX + (Width - total) * fx
                               : PosY + (Height - total) * fy;

            foreach (var c in Children)
            {
                var s = c.Style;
                var (w, h) = Measure(s);

                cursor += Row ? s.MarginLeft : s.MarginTop;

                float x = Row ? cursor
                    : PosX + s.MarginLeft + (Width - w - s.MarginLeft - s.MarginRight) * fx;
                float y = Row
                    ? PosY + s.MarginTop + (Height - h - s.MarginTop - s.MarginBottom) * fy
                    : cursor;

                DrawComponent(MacawUI, c, x, y, w, h, null!, this, null!);

                cursor += Row ? w + s.MarginRight : h + s.MarginBottom;
                cursor += Gap;
            }
        }
    }

    [Obsolete("Syntax difficult to Navigate.")]
    public class DeprButton
    {
        [Obsolete("Only compatible with DrawComponent(x, y, z, 1, 2, 3). Syntax difficult.")]
        public DeprButton(int PosX, int PosY, float Height, float Width, double? CornerRadius, Style? Style)
        {
            var ButtonRect = new SKRoundRect(SKRect.Create(PosX, PosY, Width, Height), (float?)CornerRadius ?? 0f);
        }
    }
}
