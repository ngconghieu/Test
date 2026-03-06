using UnityEngine;

public static class Const
{
    public static readonly int VelocityX = Animator.StringToHash("VelocityX");
    public static readonly int VelocityY = Animator.StringToHash("VelocityY");
    public static readonly int IsGrounded = Animator.StringToHash("Grounded");
    public static readonly int Jump = Animator.StringToHash("Jump");
    public static readonly int Dash = Animator.StringToHash("Dash");
    public static readonly int Attack = Animator.StringToHash("Attack");
    public static readonly int Hit = Animator.StringToHash("Hit");
    public static readonly int Dead = Animator.StringToHash("Dead");
    public static readonly string Ground = "Ground";
}