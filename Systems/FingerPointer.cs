using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class FingerPointer : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 720f;

    private Transform _target;
    private SpriteRenderer _sprite;

    private void Awake()
    {
        _sprite = GetComponent<SpriteRenderer>();
    }

    public void UpdateTarget(Transform target)
    {
        _target = target;
    }

    private void Update()
    {
        if (_target == null) return;

        
        _sprite.flipY = (_target.position.x < transform.position.x);
        Vector3 toTarget = _target.position - transform.position;
        
        float desiredZ = Mathf.Atan2(toTarget.y, toTarget.x) * Mathf.Rad2Deg;

        float smoothedZ = Mathf.LerpAngle(
            transform.localEulerAngles.z,
            desiredZ,
            rotationSpeed * Time.deltaTime
        );
        transform.localEulerAngles = new Vector3(0f, 0f, smoothedZ);

    }
}