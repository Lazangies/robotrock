using System;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class PlayerController : MonoBehaviour
{
    private Animator _animator;
    private Rigidbody2D _rb;
    private Collider2D _collider;
    private SpriteRenderer _renderer;
    
    private InputAction _moveAction;
    private InputAction _jumpAction;
    private InputAction _attackAction;
    
    [Header("Movement")]
    [SerializeField] private Vector2 moveVector;
    public float speed = 10f;
    public float jumpForce = 14f;
    public int jumpLevel = 1;
    public int jumpCount = 1; 
    [SerializeField] private float jumpBufferWindow = 0.15f;
    [SerializeField] private float coyoteTime = 0.1f;
    private float _coyoteTimeCounter;
    private float _jumpBufferCounter;
    
    public bool isGrounded;
    
    [SerializeField] private GameObject jumpParticles;
    [SerializeField] private GameObject jumpRings;
    
    [Header("Combat")]
    [SerializeField] private Vector2 attackVector;
    [SerializeField] private GameObject testBox;
    [SerializeField] private float boostForce = 2f;
    public int boostLevel = 1;
    public int boostCount = 5;
    public float attackCooldown = 0.2f;
    private bool _boosted = false;
    private bool _canAttack = true;
    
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
        _attackAction = InputSystem.actions.FindAction("Attack");
        _renderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        moveVector = _moveAction.ReadValue<Vector2>();
        attackVector = _attackAction.ReadValue<Vector2>();
        
        isGrounded =  GroundCheck.Instance.isGrounded;
        
        JumpInputs();
        Attack();
        SpriteControl();
    }

    void FixedUpdate()
    {
        _rb.linearVelocityX = moveVector.x * speed;
    }

    private void Jump()
    {
        jumpCount--;
        _boosted = false;
        _rb.linearVelocityY = jumpForce;
        if (isGrounded)
        {
            Instantiate(jumpParticles, transform.position + new Vector3(0, -0.5f, 0), Quaternion.identity);
        }
        else
        {
            Instantiate(jumpRings, transform.position + new Vector3(0, -1.5f, 0), Quaternion.identity);
        }
        
    }

    private void JumpInputs()
    {
        _coyoteTimeCounter = isGrounded ? coyoteTime : _coyoteTimeCounter -  Time.deltaTime;
        _jumpBufferCounter -= Time.deltaTime;
        
        if (_jumpAction.WasPressedThisFrame())
        {

            if (jumpCount > 0)
            {
                Jump();
            }
            else
            {
                _jumpBufferCounter = jumpBufferWindow;
            }
            
        }

        if (_jumpBufferCounter > 0f && _coyoteTimeCounter > 0f)
        {
            Jump();
            _jumpBufferCounter = 0f;
            _coyoteTimeCounter = 0f;
        }

        if (_jumpAction.WasReleasedThisFrame() && _rb.linearVelocityY > 0.2 && !_boosted)
        {
            _rb.linearVelocityY *= 0.5f;
        }

    }

    private void Attack()
    { 
        if (_attackAction.WasPressedThisFrame() && _canAttack)
        {
            float angle;
            if (Mathf.Abs(attackVector.x) > Mathf.Abs(attackVector.y))
            {
                angle = attackVector.x > 0 ? 0f : 180f;
            }
            else
            {
                angle = attackVector.y > 0 ? 90f : -90f;
            }
            
            Instantiate(testBox, transform.position + new Vector3(attackVector.x, attackVector.y, 0), Quaternion.Euler(0, 0, angle), transform);
            _canAttack = false;
            Invoke(nameof(ResetAttack), attackCooldown);
        }
    }

    public void AttackBoost()
    {
        if (boostCount > 0)
        {
            _boosted = true;
            _rb.linearVelocityY = boostForce;
            boostCount--;
        }
        
    }

    private void ResetAttack()
    {
        _canAttack = true;
    }


    private void SpriteControl()
    {
        if (_rb.linearVelocityX != 0)
            _renderer.flipX = _rb.linearVelocityX < 0;
        
        _animator.SetFloat("velocity", _rb.linearVelocity.magnitude);
        _animator.SetBool("grounded", isGrounded);
    }
    
}
