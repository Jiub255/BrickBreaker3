using Godot;
using System;

public partial class Brick : StaticBody2D
{
    private GpuParticles2D Particles { get; set; }
    private Sprite2D Sprite { get; set; }

    public override void _Ready()
    {
        base._Ready();

        Particles = GetNode<GpuParticles2D>("%Explosion");
        Sprite = GetNode<Sprite2D>("Sprite2D");

        Particles.Finished += Destroy;
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        Particles.Finished -= Destroy;
    }

    public int Break()
    {
        Sprite.Visible = false;
        CollisionLayer = 0x0;
        Particles.Emitting = true;
        return 1;
    }

    public void Destroy()
    {
        QueueFree();
    }
}
