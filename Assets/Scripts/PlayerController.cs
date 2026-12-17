using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rb;
    [SerializeField] private PhysicsMaterial2D material0;
    [SerializeField] private PhysicsMaterial2D material1;
    private GroundCheck _groundCheck;
    private Collider2D _collider;
    
    private InputAction _moveAction;
    private InputAction _jumpAction;
    
    public Vector2 moveVector;
    
    public float speed = 10f;
    public float groundMaxSpeed;
    public float airMaxSpeed;
    public float maxSpeed;
    public float jumpForce = 5f;
    
    public bool isGrounded;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _groundCheck = GetComponentInChildren<GroundCheck>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVector = _moveAction.ReadValue<Vector2>();
        _rb.AddForce(Vector2.right * moveVector * speed);
        _rb.linearVelocityX = Mathf.Clamp(_rb.linearVelocity.x, -maxSpeed, maxSpeed);
        
        isGrounded =  _groundCheck.isGrounded;
        switch (isGrounded)
        {
            case true:
                maxSpeed = groundMaxSpeed;
                break;
            case false:
                maxSpeed = airMaxSpeed;
                break;
        }

        if (moveVector.x != 0)
        {
             _collider.sharedMaterial = material0;
        }
        else
        {
            _collider.sharedMaterial = material1;
        }
        

        if (_jumpAction.triggered && isGrounded)
        {
            _rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
        AnimationState();
    }

    private void AnimationState()
    {
        _animator.SetFloat("velocity", _rb.linearVelocity.magnitude);
        _animator.SetBool("grounded", isGrounded);
    }
}
