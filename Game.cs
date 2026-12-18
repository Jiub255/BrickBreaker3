using Godot;
using System;

public partial class Game : Node
{
    private PackedScene LevelScene { get; set; } = GD.Load<PackedScene>("uid://uemf4ukhhi45");
    private Level Level { get; set; }
    private Hud Hud { get; set; }
    
    public override void _Ready()
    {
        base._Ready();
        
        Level = LevelScene.Instantiate() as Level;
        CallDeferred(Node.MethodName.AddChild, Level);
        Hud = GetNode<Hud>("%HUD");
        Hud.SetScore(0);

        if (Level == null)
        {
            GD.PushError("No level loaded");
            return;
        }
        
        Level.OnScored += Hud.SetScore;
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        Level.OnScored -= Hud.SetScore;
    }
}
