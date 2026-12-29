using System;
using UnityEngine;
using UnityEngine.Serialization;
using TMPro;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class Counter : MonoBehaviour
{
    public Sprite[] nums;
    public Sprite[] hundreds;

    public int count;
    public int increment = 1;

    [SerializeField] private Image image1;
    [SerializeField] private Image image2;
    
    private InputAction _input;
    
    public static Counter Instance;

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        image1.sprite = nums[0];
        image2.sprite = hundreds[0];
        _input = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        // if (_input.triggered)
        // {
        //     PlusCount(increment);
        // }
    }

    public void PlusCount(int amount)
    {
        count = (count + amount) % 11001;
        image1.sprite = nums[count % 100];
        image2.sprite = hundreds[count/ 100];
    }
}
