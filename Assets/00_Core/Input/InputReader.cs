using UnityEngine;

public class InputReader : IInputReader
{
    private readonly InputBuffer _jumpBuffer = new();
    private readonly InputBuffer _dashBuffer = new();
    private readonly InputBuffer _attackBuffer = new();

    public Vector2 Move { get; set; }
    public InputBuffer Jump => _jumpBuffer;
    public InputBuffer Dash => _dashBuffer;
    public InputBuffer Attack => _attackBuffer;

    public void Tick(float deltaTime)
    {
        Jump.Tick(deltaTime);
        Dash.Tick(deltaTime);
        Attack.Tick(deltaTime);
    }
}