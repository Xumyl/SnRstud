using UnityEngine;

public class BulletBoxVisual : MonoBehaviour
{
    [SerializeField] private float _rotateSpeed;

    private void FixedUpdate()
    {
        transform.position = new Vector3(transform.position.x, 1f, transform.position.z);
        transform.Rotate(0, _rotateSpeed, 0);
    }
}
