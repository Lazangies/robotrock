using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rb;
    private GroundCheck _groundCheck;
    
    private InputAction _moveAction;
    private InputAction _jumpAction;
    
    public Vector2 moveVector;
    
    public float groundSpeed;
    public float airSpeed;
    public float speed = 10f;
    public float groundMaxSpeed;
    public float airMaxSpeed;
    public float currentMaxSpeed;
    public float jumpForce = 5f;
    
    public bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _groundCheck = GetComponentInChildren<GroundCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVector = _moveAction.ReadValue<Vector2>();
        _rb.AddForce(new Vector2(moveVector.x, 0) * speed);
        _rb.linearVelocity = Vector2.ClampMagnitude(_rb.linearVelocity, currentMaxSpeed);
        
        isGrounded =  _groundCheck.isGrounded;

        if (_jumpAction.triggered)
        {
            _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
        
    }

    private void AnimationState()
    {
        _animator.SetFloat(0, moveVector.x);
        _animator.SetBool(1, isGrounded);
    }
}
