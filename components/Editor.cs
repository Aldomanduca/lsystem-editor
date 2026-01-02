using System;
using System.Collections.Generic;
using System.Numerics;
using Raylib_cs;

namespace LSystem_Raylib.Components;

public sealed class Editor : IDisposable
{
    // ---------------- Layout ----------------
    private readonly Vector2 _worldOffset = new(400, 0);

    // ---------------- UI ----------------
    private readonly CachedPanel _leftPanel;
    private readonly UISlider _angleSlider;
    private readonly UISlider _stepSlider;
    private struct panelProp
    {
        public int posX { get; private set; }
        public int posY { get; private set; }
        public int height { get; private set; }
        public int width { get; private set; }
        public float rounding { get; private set; }
        public int lineThickness { get; private set; }
        public int shadowOffset { get; private set; }
        public int angleSliderPosY { get; private set; }
        public int lengthSliderPosY { get; private set; }
        public int slidersWidth { get; private set; }
        public int slidersHeigth { get; private set; }
        public int insideMargin { get; private set; }
        public int titlePosY { get; private set; }
        public int axiomDescPosY { get; private set; }
        public int axiomTextPosY { get; private set; }
        public int rulesDescPosY { get; private set; }
        public int rulesTextPosY { get; private set; }

        public panelProp(int posX, int posY, int height, int width,
                         float rounding, int lineThickness, int shadowOffset, 
                         int angleSliderPosY, int lengthSliderPosY, int slidersHeigth,
                         int insideMargin, int titlePosY, int axiomDescPosY,
                         int axiomTextPosY, int rulesDescPosY, int rulesTextPosY)
        {
            this.posX = posX;
            this.posY = posY;
            this.height = height - (posY * 6);
            this.width = width;
            this.rounding = rounding;
            this.lineThickness = lineThickness;
            this.shadowOffset = shadowOffset;
            this.angleSliderPosY = angleSliderPosY;
            this.lengthSliderPosY = lengthSliderPosY;
            this.slidersWidth = width - (insideMargin * 2);
            this.slidersHeigth = slidersHeigth;
            this.insideMargin = insideMargin + posX;
            this.titlePosY = posY + titlePosY;
            this.axiomDescPosY = posY + axiomDescPosY;
            this.axiomTextPosY = posY + axiomTextPosY;
            this.rulesDescPosY = posY + rulesDescPosY;
            this.rulesTextPosY = posY + rulesTextPosY;
        }

    };

    panelProp panel;

    // ---------------- L-System ----------------
    private readonly LSystem _lsystem;
    private string _sentence;
    private readonly int _iterations = 4;

    private readonly Font _uiTitleFont;
    private readonly Font _uiFont;

    public Editor(int windowHeight)
    {

        panel = new panelProp(
            posX: 5,
            posY: 5,
            height: windowHeight,
            width: 250,
            rounding: 0.02f,
            lineThickness: 5,
            shadowOffset: 4,
            insideMargin: 30,
            titlePosY: 30,
            axiomDescPosY: 70,
            axiomTextPosY: 90,
            rulesDescPosY: 110,
            rulesTextPosY: 130,
            angleSliderPosY: 200,
            lengthSliderPosY: 240,
            slidersHeigth: 10);

        // Loading Fonts
        string fontPath = Path.Combine(AppContext.BaseDirectory, "resources");

        _uiTitleFont = Raylib.LoadFontEx(
            Path.Combine(fontPath, "Roboto-Bold.ttf"),
            32,      // base font size
            null,
            0
        );

        _uiFont = Raylib.LoadFontEx(
            Path.Combine(fontPath, "Roboto-Bold.ttf"),
            18,      // base font size
            null,
            0
        );

        // UI panel
        _leftPanel = new CachedPanel(
                                        position: new Vector2(panel.posX, panel.posY),
                                        size: new Vector2(panel.width, panel.height),
                                        rounding: panel.rounding,
                                        lineThickness: panel.lineThickness,
                                        shadowOffset: panel.shadowOffset
        );

        // Angle slider
        _angleSlider = new UISlider(
                                        new Rectangle(panel.insideMargin,
                                                      panel.angleSliderPosY + 20,
                                                      panel.slidersWidth,
                                                      panel.slidersHeigth),
                                        min: 5f,
                                        max: 60f,
                                        value: 25.7f);

        // Length slider
        _stepSlider = new UISlider(
                                        new Rectangle(panel.insideMargin,
                                                      panel.lengthSliderPosY + 20,
                                                      panel.slidersWidth,
                                                      panel.slidersHeigth),
                                        min: 2f,
                                        max: 12f,
                                        value: 6f
        );

        // L-system
        _lsystem = new LSystem("F", _angleSlider.Value, _stepSlider.Value);
        _lsystem.AddRule('F', "FF-[-F+F+F]+[+F-F-F]");
        _sentence = _lsystem.Generate(_iterations);


    }

    // ---------------- Update ----------------
    public void Update()
    {
        _angleSlider.Update();
        _stepSlider.Update();

        // Regenerate only when parameters change
        _lsystem.SetParameters(_angleSlider.Value, _stepSlider.Value);
        _sentence = _lsystem.Generate(_iterations);
    }

    // ---------------- Draw ----------------
    public void Draw()
    {
        DrawWorld();
        DrawUI();
    }

    private void DrawWorld()
    {
        Turtle.Draw(
            _sentence,
            startPosition: new Vector2(300, 750) + _worldOffset,
            startAngleDeg: -90f,
            step: _lsystem.Step,
            angleDeg: _lsystem.AngleDeg
        );
    }

    private void DrawUI()
    {
        _leftPanel.Draw();

        DrawTitleText("L-System Editor", panel.titlePosY, 32, Color.Black);

        DrawText("Axiom:", panel.axiomDescPosY, 18, Color.Black);
        DrawText(_lsystem.Axiom, panel.axiomTextPosY, 18, Color.DarkBlue);

        DrawText("Rules:", panel.rulesDescPosY, 18, Color.Black);
        DrawText(
            "F -> FF-[-F+F+F]+[+F-F-F]",
            panel.rulesTextPosY,
            18,
            Color.DarkBlue
        );

        DrawText($"Angle: {_angleSlider.Value:F1}", panel.angleSliderPosY, 18, Color.Black);
        _angleSlider.Draw();

        DrawText($"Step: {_stepSlider.Value:F1}", panel.lengthSliderPosY, 18, Color.Black);
        _stepSlider.Draw();

    }


    private void DrawTitleText(string text, float y, float size, Color color)
    {
        Raylib.DrawTextEx(
            _uiTitleFont,
            text,
            new Vector2(panel.insideMargin, y),
            size,
            1,
            color
        );
    }


    private void DrawText(string text, float y, float size, Color color)
    {
        Raylib.DrawTextEx(
            _uiFont,
            text,
            new Vector2(panel.insideMargin, y),
            size,
            1,
            color
        );
    }



    public void Dispose()
    {
        Raylib.UnloadFont(_uiTitleFont);
        Raylib.UnloadFont(_uiFont);
        _leftPanel.Dispose();
    }
}
