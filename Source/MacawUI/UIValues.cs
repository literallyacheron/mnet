using Silk.NET.Windowing;
using SkiaSharp;
using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace MNET.Cockatiel.Core.MacawUI
{
    public class UIValues
    {
        public static void Outset(SKCanvas Canvas, SKRect MathRect, Style Style)
        {
            var Light = Style.Border.BorderColour.Value;
            var Dark = new SKColor(
                (byte)(Light.Red * 0.6f),
                (byte)(Light.Green * 0.6f),
                (byte)(Light.Blue * 0.6f),
                Light.Alpha);
            float s = Style.Border.BorderWidth;
            float d = Math.Min(MathRect.Width, MathRect.Height) / 2;
            using var topLeft = new SKPath();
            topLeft.MoveTo(MathRect.Left - s, MathRect.Top - s);
            topLeft.LineTo(MathRect.Right + s, MathRect.Top - s);
            topLeft.LineTo(MathRect.Right - d, MathRect.Top + d);
            topLeft.LineTo(MathRect.Left + d, MathRect.Bottom - d);
            topLeft.LineTo(MathRect.Left - s, MathRect.Bottom + s);
            topLeft.Close();

            using var paint = new SKPaint { IsAntialias = true, StrokeWidth = s, Style = SKPaintStyle.Stroke };

            void DrawHalf(SKClipOperation clip, SKColor colour)
            {
                Canvas.Save();
                Canvas.ClipPath(topLeft, clip, true);
                paint.Color = colour;
                Canvas.DrawRoundRect(MathRect, Style.CornerRadius, Style.CornerRadius, paint);
                Canvas.Restore();
            }

            DrawHalf(SKClipOperation.Intersect, Light);
            DrawHalf(SKClipOperation.Difference, Dark);
        }
        public static void Inset(SKCanvas Canvas, SKRect MathRect, Style Style)
        {
            var Light = Style.Border.BorderColour.Value;
            var Dark = new SKColor(
                (byte)(Light.Red * 0.6f),
                (byte)(Light.Green * 0.6f),
                (byte)(Light.Blue * 0.6f),
                Light.Alpha);
            float s = Style.Border.BorderWidth;
            float d = Math.Min(MathRect.Width, MathRect.Height) / 2;
            using var topLeft = new SKPath();
            topLeft.MoveTo(MathRect.Left - s, MathRect.Top - s);
            topLeft.LineTo(MathRect.Right + s, MathRect.Top - s);
            topLeft.LineTo(MathRect.Right - d, MathRect.Top + d);
            topLeft.LineTo(MathRect.Left + d, MathRect.Bottom - d);
            topLeft.LineTo(MathRect.Left - s, MathRect.Bottom + s);
            topLeft.Close();

            using var paint = new SKPaint { IsAntialias = true, StrokeWidth = s, Style = SKPaintStyle.Stroke };

            void DrawHalf(SKClipOperation clip, SKColor colour)
            {
                Canvas.Save();
                Canvas.ClipPath(topLeft, clip, true);
                paint.Color = colour;
                Canvas.DrawRoundRect(MathRect, Style.CornerRadius, Style.CornerRadius, paint);
                Canvas.Restore();
            }

            DrawHalf(SKClipOperation.Intersect, Dark);
            DrawHalf(SKClipOperation.Difference, Light);
        }
    }
}
