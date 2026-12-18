using Godot;
using System;

public partial class Level : Node2D
{
    public event Action<int> OnScored;

    private int _score;
    
    private Ball Ball { get; set; }
    private int Score
    {
        get => _score;
        set
        {
            _score = value;
            OnScored?.Invoke(_score);
        }
    }
    
    public override void _Ready()
    {
        base._Ready();

        Ball = GetNode<Ball>("%Ball");

        Ball.OnBrickBroken += AddScore;
    }

    public override void _ExitTree()
    {
        base._ExitTree();

        Ball.OnBrickBroken -= AddScore;
    }

    private void AddScore(int points)
    {
        Score += points;
    }
}
