using UnityEngine;

public class BulletBox : MonoBehaviour
{
    [SerializeField] private float _timer;
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private string _bulletType;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Soldier"))
        {
            TeamController.instance.SetBullets(_bulletPrefab, _timer, _bulletType);
            Destroy(gameObject);
        }

    }
}
