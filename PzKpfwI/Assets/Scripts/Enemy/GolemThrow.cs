using UnityEngine;

public class GolemThrow : MonoBehaviour
{
    [SerializeField] private EnemyThrowAttack _attackScript;


    public void Starter()
    {
        _attackScript.SpawnProjectile();
    }
}
