using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace LSystem_Raylib.Components
{
    static class Turtle
    {
        private struct State
        {
            public Vector2 Position;
            public float AngleDeg;

            public State(Vector2 pos, float angle)
            {
                Position = pos;
                AngleDeg = angle;
            }
        }

        public static void Draw(
            string sentence,
            Vector2 startPosition,
            float startAngleDeg,
            float step,
            float angleDeg
        )
        {
            Vector2 position = startPosition;
            float angle = startAngleDeg;
            var stack = new Stack<State>();

            foreach (char c in sentence)
            {
                switch (c)
                {
                    case 'F':
                        Vector2 newPos = position + step * new Vector2(
                            MathF.Cos(MathF.PI / 180f * angle),
                            MathF.Sin(MathF.PI / 180f * angle)
                        );
                        Raylib.DrawLineV(position, newPos, Color.Lime);
                        position = newPos;
                        break;
                    case '+':
                        angle += angleDeg;
                        break;
                    case '-':
                        angle -= angleDeg;
                        break;
                    case '[':
                        stack.Push(new State(position, angle));
                        break;
                    case ']':
                        if (stack.Count > 0)
                        {
                            var state = stack.Pop();
                            position = state.Position;
                            angle = state.AngleDeg;
                        }
                        break;
                }
            }
        }
    }
}
