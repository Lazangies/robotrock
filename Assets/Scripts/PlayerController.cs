using System;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rb;
    // [SerializeField] private PhysicsMaterial2D material0;
    // [SerializeField] private PhysicsMaterial2D material1;
    private Collider2D _collider;
    private SpriteRenderer _renderer;
    
    private InputAction _moveAction;
    private InputAction _jumpAction;

    [SerializeField] private Vector2 moveVector;
    [SerializeField] private float jumpBufferWindow = 0.15f;
    [SerializeField] private float coyoteTime = 0.1f;
    
    [SerializeField] private GameObject jumpParticles;
    
    private float _coyoteTimeCounter;
    private float _jumpBufferCounter;
    
    public float speed = 10f;
    public float jumpForce = 14f;
    
    public bool isGrounded;
    
    // public float groundMaxSpeed;
    // public float airMaxSpeed;
    // public float maxSpeed;
    
    public static PlayerController Instance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }

    void Start()
    {
        _animator = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();
        _moveAction = InputSystem.actions.FindAction("Move");
        _jumpAction = InputSystem.actions.FindAction("Jump");
        _renderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVector = _moveAction.ReadValue<Vector2>();
        
        isGrounded =  GroundCheck.Instance.isGrounded;
        
        _coyoteTimeCounter = isGrounded ? coyoteTime : _coyoteTimeCounter -  Time.deltaTime;
        _jumpBufferCounter -= Time.deltaTime;
        
        if (_jumpAction.WasPressedThisFrame())
        {
            _jumpBufferCounter = jumpBufferWindow;
        }

        if (_jumpBufferCounter > 0f && _coyoteTimeCounter > 0f)
        {
            Jump();
            _jumpBufferCounter = 0f;
            _coyoteTimeCounter = 0f;
        }

        if (_jumpAction.WasReleasedThisFrame() && _rb.linearVelocityY > 0.2)
        {
            _rb.linearVelocityY *= 0.1f;
        }
        
        // _rb.AddForce(Vector2.right * moveVector * speed);
        // _rb.linearVelocityX = Mathf.Clamp(_rb.linearVelocity.x, -maxSpeed, maxSpeed);
        
        
        // switch (isGrounded)
        // {
        //     case true:
        //         maxSpeed = groundMaxSpeed;
        //         break;
        //     case false:
        //         maxSpeed = airMaxSpeed;
        //         break;
        // }

        // if (moveVector.x != 0)
        // {
        //      _collider.sharedMaterial = material0;
        // }
        // else
        // {
        //     _collider.sharedMaterial = material1;
        // }
        
        

        if (_rb.linearVelocityX > 0)
        {
            _renderer.flipX = false;
        }
        else if (_rb.linearVelocityX < 0)
        {
            _renderer.flipX = true;
        }

        
        AnimationState();
    }

    void FixedUpdate()
    {
        _rb.linearVelocityX = moveVector.x * speed;
    }

    private void Jump()
    {
        _rb.linearVelocityY = jumpForce;
        Instantiate(jumpParticles, transform.position + new Vector3(0, -0.5f, 0), Quaternion.identity);
    }
    

    private void AnimationState()
    {
        _animator.SetFloat("velocity", _rb.linearVelocity.magnitude);
        _animator.SetBool("grounded", isGrounded);
    }
    
}
