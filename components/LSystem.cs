using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LSystem_Raylib.Components
{
    class LSystem
    {
        public string Axiom { get; }
        public float AngleDeg { get; private set; }
        public float Step { get; private set; }

        private readonly Dictionary<char, string> _rules = new();

        public LSystem(string axiom, float angleDeg, float step)
        {
            Axiom = axiom;
            AngleDeg = angleDeg;
            Step = step;
        }

        public void AddRule(char symbol, string replacement) => _rules[symbol] = replacement;

        public string Generate(int iterations)
        {
            string current = Axiom;

            for (int i = 0; i < iterations; i++)
            {
                var next = new System.Text.StringBuilder();

                foreach (char c in current)
                {
                    if (_rules.TryGetValue(c, out var replacement))
                        next.Append(replacement);
                    else
                        next.Append(c);
                }

                current = next.ToString();
            }

            return current;
        }

        public void SetParameters(float angleDeg, float step)
        {
            AngleDeg = angleDeg;
            Step = step;
        }




    }
}
