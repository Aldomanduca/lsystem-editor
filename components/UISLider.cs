using Raylib_cs;
using System.Numerics;

namespace LSystem_Raylib.Components;
class UISlider
{
    public Rectangle Bounds;
    public float Min;
    public float Max;
    public float Value;

    private bool _dragging;

    public UISlider(Rectangle bounds, float min, float max, float value)
    {
        Bounds = bounds;
        Min = min;
        Max = max;
        Value = value;
    }

    public void Update()
    {
        Vector2 mouse = Raylib.GetMousePosition();

        Rectangle handle = GetHandleRect();

        if (Raylib.IsMouseButtonPressed(MouseButton.Left) &&
            Raylib.CheckCollisionPointRec(mouse, handle))
        {
            _dragging = true;
        }

        if (Raylib.IsMouseButtonReleased(MouseButton.Left))
            _dragging = false;

        if (_dragging)
        {
            float t = (mouse.X - Bounds.X) / Bounds.Width;
            t = Math.Clamp(t, 0f, 1f);
            Value = Min + t * (Max - Min);
        }
    }

    public void Draw()
    {
        Raylib.DrawRectangleRec(Bounds, Color.DarkGray);

        Rectangle handle = GetHandleRect();
        Raylib.DrawRectangleRec(handle, Color.LightGray);
    }

    private Rectangle GetHandleRect()
    {
        float t = (Value - Min) / (Max - Min);
        float x = Bounds.X + t * Bounds.Width - 6;
        return new Rectangle(x, Bounds.Y - 4, 12, Bounds.Height + 8);
    }
}
