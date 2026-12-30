using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static MNET.Cockatiel.Render2D.NativeObject;

namespace MNET.Cockatiel.Render2D
{
    public class UIRender
    {
        public IPlatformWindow CreateWindow(int width, int height, WindowOptions windowOptions)
        {
            ReadOnlySpan<uint> Pixels = new uint[width * height];
            IPlatformWindow Window = IPlatformWindow.Create(windowOptions);
            Window.Display(Pixels, width, height);
            return Window;
        }
    }

    public sealed class Render2D(int canvasWidth, int canvasHeight)
    {
        public int Width => canvasWidth;
        public int Height => canvasHeight;
        public uint[] Pixels { get; } = new uint[canvasWidth * canvasHeight];

        public void BaseDraw(uint colour) => Array.Fill(Pixels, colour);

        public void RectDraw(uint colour, int posX, int posY, int width, int height)
        {
            int x0 = Math.Max(posX, 0), x1 = Math.Min(posX + width, Width);
            int y0 = Math.Max(posY, 0), y1 = Math.Min(posY + height, Height);
            if (x0 >= x1) return;

            for (int row = y0; row < y1; row++)
            {
                int start = row * Width + x0;
                for (int i = start; i < start + (x1 - x0); i++)
                    Pixels[i] = colour;
            }
        }
    }

    public record RenderObject()
    {
        public uint ArrayContent { get; } = 0;
    }
}
