using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D)), RequireComponent(typeof(BoxCollider2D))]
public class Player : MonoBehaviour
{
    [AutoAssign][SerializeField] protected Animator animator;
    [AutoAssign][SerializeField] protected Rigidbody2D rb;
    [AutoAssign][SerializeField] protected BoxCollider2D boxCollider;

    [SerializeField] private PlayerStats _stats = new();

    private IInputReader _inputReader;

    private void Awake()
    {
        rb.gravityScale = _stats.GravityScale;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        boxCollider.offset = _stats.ColliderOffset;
        boxCollider.size = _stats.ColliderSize;
    }

    private void Start()
    {
        _inputReader ??= ServicesLocator.Get<IInputReader>();
    }

    private void Update()
    {
        animator.SetBool(Const.IsGrounded, _stats.isGrounded);
        if (_inputReader.Move.x != 0) transform.localScale = new(GetDir(_inputReader.Move.x), 1);
        rb.linearVelocityX = _inputReader.Move.x * _stats.Speed;
        animator.SetFloat(Const.VelocityX, Mathf.Abs(rb.linearVelocityX));

        if (_inputReader.Jump.IsValid)
        {
            _inputReader.Jump.Consume();
            animator.SetTrigger(Const.Jump);
            rb.AddForce(Vector2.up * _stats.JumpForce, ForceMode2D.Impulse);
        }
    }

    private void FixedUpdate()
    {
        CheckGround();
    }

    private void CheckGround()
    {
        var layerMask = LayerMask.GetMask(Const.Ground);
        var hit = Physics2D.Raycast(transform.position, Vector2.down, _stats.CheckGroundRadius, layerMask);
        _stats.isGrounded = hit ? true : false;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * _stats.CheckGroundRadius);
    }

    private float GetDir(float velocityX)
    {
        if (velocityX == 0) return default;
        return velocityX > 0 ? 1 : -1;
    }


}

[System.Serializable]
public class PlayerStats
{
    [Header("Tech Stats")]
    public float GravityScale = 7f;
    public Vector2 ColliderOffset = new(0, 1.035f);
    public Vector2 ColliderSize = new(0.55f, 2.07f);
    public float CheckGroundRadius = 0.2f;

    [Header("Player Stats")]
    public float Speed = 10f;
    public float JumpForce = 20f;
    public bool isGrounded;

}
