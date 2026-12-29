using UnityEngine;

public class BoltCollectable : MonoBehaviour
{
    private Collider2D _collider;
    [SerializeField] private int value = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _collider = GetComponent<Collider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Player" | other.tag == "PlayerAttack")
        {
            Counter.Instance.PlusCount(value);
            gameObject.SetActive(false);
        }
    }
}
