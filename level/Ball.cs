using Godot;
using System;

public partial class Ball : RigidBody2D
{
    public event Action<int> OnBrickBroken;

    [Export] private float SpeedMultiplier { get; set; } = 1.05f;
    
    public override void _Ready()
    {
        base._Ready();

        BodyEntered += OnBodyEntered;
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        BodyEntered -= OnBodyEntered;
    }

    private void OnBodyEntered(Node body)
    {
        if (body is Brick brick)
        {
            int points = brick.Break();
            OnBrickBroken?.Invoke(points);
        }

        if (body is Paddle)
        {
            LinearVelocity *= SpeedMultiplier;
            GD.Print($"Speed: {LinearVelocity.Length()}");
        }
    }
}
