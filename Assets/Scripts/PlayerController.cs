using System;
using System.Linq.Expressions;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;
using System.Collections;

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
    [SerializeField]private float impactTime = 0.1f;
    private bool _isAttacking;
    
    [Header("Slopes")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float snapDistance = 0.3f;
    private float _defaultGravity;
    private bool _launched;
    private bool _wasOnSurface;
    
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
        _defaultGravity = _rb.gravityScale;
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
        float move = moveVector.x * speed;

        RaycastHit2D hit = Physics2D.Raycast(_collider.bounds.center, Vector2.down,
            _collider.bounds.extents.y + snapDistance, groundLayer);
        bool nearSurface = hit.collider != null;

        bool touching = isGrounded && _collider.IsTouchingLayers(groundLayer);

        // landed, even if only on an edge
        Vector2 normal = nearSurface ? hit.normal : Vector2.up;
        if (_launched && touching && Vector2.Dot(_rb.linearVelocity, normal) <= 0.01f)
            _launched = false;

        bool onSurface = nearSurface && !_launched;
        bool holdStill = touching && !_launched && move == 0f;

        if (holdStill)
        {
            _rb.linearVelocity = Vector2.zero;
        }
        else if (onSurface)
        {
            _rb.linearVelocity = -Vector2.Perpendicular(hit.normal) * move;
        }
        else
        {
            if (_wasOnSurface && !_launched && _rb.linearVelocityY > 0f)
                _rb.linearVelocityY = 0f;

            _rb.linearVelocityX = move;
        }

        _rb.gravityScale = holdStill ? 0f : _defaultGravity;
        _wasOnSurface = onSurface;
    }

    private void Jump()
    {
        jumpCount--;
        _boosted = false;
        _launched = true;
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
            _rb.linearVelocityY *= 0.3f;
        }

    }

    private void Attack()
    {
        if (_attackAction.WasPressedThisFrame() && _canAttack)
        {
            _isAttacking = true;
            Debug.Log("no flip");
            float angle;
            if (Mathf.Abs(attackVector.x) > Mathf.Abs(attackVector.y))
            {
                angle = attackVector.x > 0 ? 0f : 180f;
                _animator.SetTrigger("attack_H");
                if (attackVector.x > 0)
                {
                    _renderer.flipX = false;
                }
                else
                {
                    _renderer.flipX = true;
                }
            }
            else
            {
                angle = attackVector.y > 0 ? 90f : -90f;
                if (attackVector.y > 0)
                {
                    _animator.SetTrigger("attack_U");
                }
                else
                {
                    _animator.SetTrigger("attack_D");
                }
            }
            
            Instantiate(testBox, transform.position + new Vector3(attackVector.x, attackVector.y, 0), Quaternion.Euler(0, 0, angle), transform);
            _canAttack = false;
            Invoke(nameof(ResetAttack), attackCooldown);
        }
    }

    //0 = Grounded horizontal attack, no boost
    //1 = Air horizontal attack/Down attack, up boost
    //2 = Upwards attack, down boost
    public void AttackBoost(int boostType)
    {
        if (boostCount > 0 && boostType != 0)
        {
            _boosted = true;
            StartCoroutine(Freeze(impactTime));
            if (boostType == 1)
            {
                _rb.linearVelocityY = boostForce;
                boostCount--;
            }
            else
            {
                _rb.linearVelocityY = -boostForce * 0.6f;
            }
            _launched = true;
        }
        
    }

    private void ResetAttack()
    {
        _canAttack = true;
        _isAttacking = false;
        Debug.Log("can flip");
    }


    private void SpriteControl()
    {
        if (_rb.linearVelocityX != 0 && !_isAttacking)
        {
            if (_rb.linearVelocityX < -0.1)
            {
                _renderer.flipX = true;
            }
            else if (_rb.linearVelocityX > 0.1)
            {
                _renderer.flipX = false;
            }
        }
        
        
        _animator.SetFloat("velocity", _rb.linearVelocity.magnitude);
        _animator.SetBool("grounded", isGrounded);
    }

    IEnumerator Freeze(float seconds)
    {
        float previousTimeScale = Time.timeScale;
        Time.timeScale = 0;
        
        yield return new WaitForSecondsRealtime(seconds);
        
        Time.timeScale = previousTimeScale;
    }
    
}
