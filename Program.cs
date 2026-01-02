using Raylib_cs;
using LSystem_Raylib.Components;

class Program
{

    static void Main()
    {
        int _windowWidth = 1200;
        int _windowHeight = 800;

        Raylib.SetConfigFlags(ConfigFlags.Msaa4xHint);
        Raylib.InitWindow(_windowWidth, _windowHeight, "L-System Editor");
        Raylib.SetTargetFPS(60);

        using var editor = new Editor(_windowHeight);

        while (!Raylib.WindowShouldClose())
        {
            editor.Update();

            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.SkyBlue);
            editor.Draw();
            Raylib.EndDrawing();
        }

        Raylib.CloseWindow();
    }
}
