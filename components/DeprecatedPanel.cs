using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSystem_Raylib.Components
{
    internal class DeprecatedPanel
    {
        public Rectangle Body { get; }
        public Rectangle Outline { get; }
        public Rectangle Shadow { get; }

        public float Rounding { get; }
        public int LineThickness { get; }

        public Color BodyColor { get; set; } = Color.White;
        public Color OutlineColor { get; set; } = Color.Red;
        public Color ShadowColor { get; set; } = Color.DarkGray;

        public DeprecatedPanel(
            float x,
            float y,
            float width,
            float height,
            float rounding,
            int lineThickness,
            float shadowOffset
        )
        {
            Rounding = rounding;
            LineThickness = lineThickness;

            //shadowOffset += lineThickness;

            Body = new Rectangle(x, y, width, height);

            Outline = new Rectangle(
                x,
                y,
                width - (lineThickness / 2f),
                height - (lineThickness / 2f)
            );

            Shadow = new Rectangle(
                x - shadowOffset,
                y + shadowOffset,
                width,
                height
            );
        }

        public void Draw()
        {
            Raylib.DrawRectangleRounded(Shadow, Rounding, 0, ShadowColor);
            Raylib.DrawRectangleRounded(Body, Rounding, 0, BodyColor);
            Raylib.DrawRectangleRoundedLinesEx(
                Outline,
                Rounding,
                0,
                LineThickness,
                OutlineColor
            );
        }

    }
}
