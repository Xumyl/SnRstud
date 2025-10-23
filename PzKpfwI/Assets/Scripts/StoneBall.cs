using UnityEngine;

public class StoneBall : MonoBehaviour
{
    [HideInInspector] public float _flySpeed;
    [HideInInspector] public float _damage;

    private void Start()
    {
        Destroy(gameObject, 2f);
    }
    private void FixedUpdate()
    {
        transform.position += -transform.forward * _flySpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Soldier"))
        {
            if (TeamController.instance.soldiers.Count > 0)
            {
                TeamController.instance.RemoveSoldier();
            }
            else
            {
                other.gameObject.GetComponent<PlayerHealth>().Damage(_damage);
            }

            Collider enemyCollider = GetComponent<Collider>();
            TriggerZone.instance.RemoveEnemyCollider(enemyCollider);
            Destroy(gameObject);
        }
    }
}
