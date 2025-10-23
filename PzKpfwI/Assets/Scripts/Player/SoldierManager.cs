using UnityEngine;

public class SoldierManager : MonoBehaviour
{
    public SoldierMovement _soldierMovement;
    public Animator _animator;
    public ShootingController _shootingController;

    public void Initialize(Transform targetPoint)
    {
        _soldierMovement.targetPoint = targetPoint;
    }
}
