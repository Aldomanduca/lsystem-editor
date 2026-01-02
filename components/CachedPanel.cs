using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LSystem_Raylib.Components
{
    class CachedPanel : IDisposable
    {
        private RenderTexture2D _cache;
        private bool _dirty = true;

        public Vector2 Position { get; private set; }
        public Vector2 Size { get; }

        public float Rounding { get; }
        public int LineThickness { get; }
        public float ShadowOffset { get; }

        public Color BodyColor { get; set; } = Color.White;
        public Color OutlineColor { get; set; } = Color.Red;
        public Color ShadowColor { get; set; } = Color.DarkGray;

        public CachedPanel(Vector2 position, Vector2 size, float rounding, int lineThickness, float shadowOffset)
        {
            Position = position;
            Size = size;
            Rounding = rounding;
            LineThickness = lineThickness;
            ShadowOffset = shadowOffset + lineThickness;

            _cache = Raylib.LoadRenderTexture((int)size.X + 20, (int)size.Y + 20);
        }

        public void SetPosition(Vector2 newPosition) => Position = newPosition;

        public void Invalidate() => _dirty = true;

        public void Draw()
        {
            if (_dirty)
                RedrawCache();

            Raylib.DrawTexture(_cache.Texture, (int)Position.X, (int)Position.Y, Color.White);
        }

        private void RedrawCache()
        {
            _dirty = false;

            Raylib.BeginTextureMode(_cache);
            Raylib.ClearBackground(Color.Blank);

            Rectangle body = new Rectangle(10, 10, Size.X, Size.Y);
            Rectangle outline = new Rectangle(10, 10, Size.X - LineThickness / 2f, Size.Y - LineThickness / 2f);
            Rectangle shadow = new Rectangle(10 - ShadowOffset, 10 - ShadowOffset, Size.X, Size.Y);

            Raylib.DrawRectangleRounded(shadow, Rounding, 0, ShadowColor);
            Raylib.DrawRectangleRounded(body, Rounding, 0, BodyColor);
            Raylib.DrawRectangleRoundedLinesEx(outline, Rounding, 0, LineThickness, OutlineColor);

            Raylib.EndTextureMode();
        }

        public void Dispose() => Raylib.UnloadRenderTexture(_cache);
    }
}
