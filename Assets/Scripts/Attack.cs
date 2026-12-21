using System;
using UnityEngine;

public class Attack : MonoBehaviour
{
    private bool boosted = false;
    public Vector2 direction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        
        if (other.CompareTag("Ground") && boosted == false)
        {
            Debug.Log("boost");
            PlayerController.Instance.AttackBoost();
            boosted = true;
        }
    }
}
