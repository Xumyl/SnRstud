using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [SerializeField] private float _damage;

    private void Start()
    {
        float damageModifier = DifficultyManager.Instance.GetDamageMultiplier();

        _damage = _damage * damageModifier;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Soldier"))
        {
            if (TeamController.instance.soldiers.Count > 0)
            {
                TeamController.instance.RemoveSoldier();
            }
            else
            {
                collision.gameObject.GetComponent<PlayerHealth>().Damage(_damage);
            }

            Collider enemyCollider = GetComponent<Collider>();
            TriggerZone.instance.RemoveEnemyCollider(enemyCollider);
            Destroy(gameObject);
        }
    }
}
