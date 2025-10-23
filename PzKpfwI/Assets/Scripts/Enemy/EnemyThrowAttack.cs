using UnityEngine;

public class EnemyThrowAttack : MonoBehaviour
{
    [SerializeField] private float _projectileDamage;
    [SerializeField] private float _projectileSpeed;

    [SerializeField] private Transform _projectileSpawnPoint;
    [SerializeField] private GameObject _projectilePrefab;

    private void Start()
    {
        float damageModifier = DifficultyManager.Instance.GetDamageMultiplier();

        _projectileDamage = _projectileDamage * damageModifier;
    }

    public void SpawnProjectile()
    {
        GameObject newProjectile = Instantiate(_projectilePrefab, transform.position, Quaternion.identity, null);

        StoneBall stoneBall = newProjectile.GetComponent<StoneBall>();

        if (stoneBall != null)
        {
            stoneBall._damage = _projectileDamage;
            stoneBall._flySpeed = _projectileSpeed;
        }

    }
}
