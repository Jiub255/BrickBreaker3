using Godot;
using System;

public partial class Hud : CanvasLayer
{
    private Label ScoreLabel { get; set; }

    public override void _Ready()
    {
        base._Ready();

        ScoreLabel = GetNode<Label>("%Score");
    }

    public void SetScore(int score)
    {
        ScoreLabel.Text = $"Score: {score}";
    }
}
