using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float pixelsPerUnit = 8f;
    
    private Vector3 _velocity;
    private Vector3 _smoothPos;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        _smoothPos = transform.position;
    }

    // Update is called once per frame
    void LateUpdate()
    {
        Vector3 targetPosition = PlayerController.Instance.transform.position + offset;
        _smoothPos = Vector3.SmoothDamp(_smoothPos, targetPosition, ref _velocity, smoothTime);
        
        transform.position = new Vector3(
            Mathf.Round(_smoothPos.x * pixelsPerUnit) / pixelsPerUnit,
            Mathf.Round(_smoothPos.y * pixelsPerUnit) / pixelsPerUnit,
            _smoothPos.z);
    }
}
