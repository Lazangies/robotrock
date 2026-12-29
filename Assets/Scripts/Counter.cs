using UnityEngine;
using UnityEngine.Serialization;

public class Counter : MonoBehaviour
{
    public Sprite[] nums;
    public Sprite[] hundreds;

    public int count;
    
    [SerializeField] private SpriteRenderer renderer1;
    [SerializeField] private SpriteRenderer renderer2;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
