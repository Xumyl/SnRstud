using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform _tartet;

    [SerializeField] private float _speed;

    [SerializeField] private Vector3 _offset;

    private void Update()
    {
        Vector3 _targetPosition = new Vector3 (_offset.x, _offset.y, _tartet.position.z + _offset.z);
        transform.position = Vector3.MoveTowards(transform.position, _targetPosition, _speed);
    }
}
