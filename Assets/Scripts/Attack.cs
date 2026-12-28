using System;
using UnityEngine;

public class Attack : MonoBehaviour
{
    private bool _boosted = false;
    public Vector2 direction;

    private int _boostType;
    //0 = Grounded horizontal attack, no boost
    //1 = Air horizontal attack/Down attack, up boost
    //2 = Upwards attack, down boost
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bool isGrounded = PlayerController.Instance.isGrounded;
        
        if (Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, 180f)) < 0.1f)
        {
            GetComponentInChildren<SpriteRenderer>().flipY = true;
        }

        
        if (AngleCheck(0f) | AngleCheck(180f))
        {
            _boostType = 1;
            if (isGrounded)
            {
                _boostType = 0;
            }
        }
        else if(AngleCheck(90f))
        {
            _boostType = 2;
        }
        else if (AngleCheck(270f))
        {
            _boostType = 1;
            
        }
        Debug.Log(_boostType);


    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        
        if (other.CompareTag("Ground") && _boosted == false)
        {
            PlayerController.Instance.AttackBoost(_boostType);
            _boosted = true;
        }
    }

    private bool AngleCheck(float angle)
    {
        return Mathf.Abs(Mathf.DeltaAngle(transform.eulerAngles.z, angle)) < 0.1f;
    }
}
