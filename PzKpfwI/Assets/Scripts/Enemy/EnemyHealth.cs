using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _currentHealth;

    [SerializeField] private int _coinDropMin;
    [SerializeField] private int _coinDropMax;
    private float _coinDrop;
    [SerializeField] private GameObject _coinPrefab;



    private void Start()
    {
        float healthModifier = DifficultyManager.Instance.GetHealthMultiplier();

        _maxHealth = _maxHealth * healthModifier;

        _currentHealth = _maxHealth;

        _coinDrop = Random.Range(_coinDropMin, _coinDropMax + 1);
    }

    public void Damage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            Collider enemyCollider = GetComponent<Collider>();
            TriggerZone.instance.RemoveEnemyCollider(enemyCollider);

            Vector3 spawnOffset = new Vector3(transform.position.x, 1, transform.position.z);

            for (int i = 0; i <= _coinDrop; i++)
            {
                Instantiate(_coinPrefab, spawnOffset, Quaternion.identity, null);
            }

            Destroy(gameObject);
        }
    }
}
