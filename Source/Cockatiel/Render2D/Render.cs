using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;
using static MNET.Cockatiel.Render2D.NativeObject;

namespace MNET.Cockatiel.Render2D
{
    public class UIRender
    {
        public sealed class UIWindow : IDisposable
        {
            private readonly IPlatformWindow _window;
            private Render2D _surface;
            public uint BaseColour { get; set; } = 0;
            public List<RenderObject> Objects { get; } = new();
            public List<InputEvent> Events { get; } = new();

            public UIWindow(WindowOptions options)
            {
                _window = IPlatformWindow.Create(options);
                _surface = new Render2D(options.Height, options.Width);
            }

            public bool Update()
            {
                Events.Clear();
                while (_window.PollEvent(out var e))
                {
                    if (e.Type == InputType.Close)
                        return false;

                    if (e.Type == InputType.Resize && e.PosX > 0 && e.PosY > 0)
                        _surface = new Render2D((int)e.PosY, (int)e.PosX);

                    Events.Add(e);
                }

                _surface.BaseDraw(BaseColour);
                foreach (RenderObject r in Objects)
                {
                    if (r.objectShape == ObjectShape.Rect)
                        _surface.RectDraw(r.colour, r.PosX, r.PosY, r.Width, r.Height);
                }
                _window.Display(_surface.Pixels, _surface.Width, _surface.Height);
                Thread.Sleep(16);
                return true;
            }

            public void Dispose() => _window.Dispose();
        }

        public sealed class Render2D(int canvasHeight, int canvasWidth)
        {
            public int Width => canvasWidth;
            public int Height => canvasHeight;
            public uint PostColour;
            public uint[] Pixels { get; } = new uint[canvasWidth * canvasHeight];

            public void BaseDraw(uint colour) { Array.Fill(Pixels, colour); PostColour = colour; }

            public void RectDraw(uint colour, int posX, int posY, int height, int width)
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
            required public ObjectShape objectShape { get; init; }
            required public uint colour { get; init; }
            required public int Height { get; init; }
            required public int Width { get; init; }
            required public int PosX { get; init; }
            required public int PosY { get; init; }
            public int CornerRadius { get; init; } = 0;
        }

        public enum ObjectShape
        {
            Rect,
            Circle,
            Vector,
            Polygon
        }
    }
}
