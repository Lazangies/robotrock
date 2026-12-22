using System;
using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public bool isGrounded;
    [SerializeField] private LayerMask groundLayer;
    
    public static GroundCheck Instance;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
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

    private bool IsGround(Collider2D other)
    {
        return (groundLayer.value & (1 << other.gameObject.layer)) != 0;
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (IsGround(other))
        {
            isGrounded = true;
            PlayerController.Instance.jumpCount = PlayerController.Instance.jumpLevel;
            PlayerController.Instance.boostCount = PlayerController.Instance.boostLevel + 1;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (IsGround(other))
        {
            isGrounded = false;
        }
    }
}
