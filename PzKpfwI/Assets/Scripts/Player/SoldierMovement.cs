using UnityEngine;

public class SoldierMovement : MonoBehaviour
{
    [Header("Movement")]
    public Transform targetPoint;

    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _horizontalLimit;


    private void Update()
    {
        Vector3 targetPosition = targetPoint.position;
                
        targetPosition.x = Mathf.Clamp(targetPosition.x, -_horizontalLimit, _horizontalLimit);

        transform.position = Vector3.MoveTowards(transform.position, targetPoint.position, _moveSpeed);
        transform.position = new Vector3
            (Mathf.Clamp(targetPosition.x, -_horizontalLimit, _horizontalLimit),
            transform.position.y,
            transform.position.z);
    }
}
