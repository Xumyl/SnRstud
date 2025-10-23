using UnityEngine;

public class CoinTrigger : MonoBehaviour
{
    [SerializeField] private float _coinValue;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player") || other.gameObject.CompareTag("Soldier"))
        {
            TeamPickUp.instance.CoinPickUp(_coinValue);
            Destroy(gameObject);
        }
    }
}
