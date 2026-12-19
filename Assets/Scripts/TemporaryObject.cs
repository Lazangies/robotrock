using UnityEngine;
using System.Collections;

public class TemporaryObject : MonoBehaviour
{
    [SerializeField] private float duration;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(Delete(duration));
    }

    private IEnumerator Delete(float time)
    {
        yield return new WaitForSeconds(time);
        Destroy(gameObject);
    }
}
