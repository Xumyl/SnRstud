using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _runningSpeed;

    private void Start()
    {
        transform.Rotate(0, 180, 0);
        transform.position = new Vector3 (Random.Range(-2f, 2f), transform.position.y, transform.position.z);
    }

    private void FixedUpdate()
    {
        transform.position += transform.forward * _runningSpeed;
    }
}
