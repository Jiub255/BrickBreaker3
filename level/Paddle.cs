using Godot;
using System;

public partial class Paddle : CharacterBody2D
{
    public override void _PhysicsProcess(double delta)
    {
        base._PhysicsProcess(delta);

        float x = GetGlobalMousePosition().X;
        GlobalPosition = new Vector2(x, GlobalPosition.Y);
    }
}
