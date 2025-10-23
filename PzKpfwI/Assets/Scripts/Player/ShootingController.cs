using System.Collections;
using UnityEngine;

public class ShootingController : MonoBehaviour
{
    public Animator animator;
    public GameObject bulletPrefab;

    [SerializeField] private float _reloadingTime;
    [SerializeField] private Transform _shootingPoint;

    private Coroutine _shootingTimer;


    public void StartShooting()
    {
        if (_shootingTimer != null) return;
        _shootingTimer = StartCoroutine(ShootingTimer());

        animator.SetBool("isShooting", true);
    }
    public void StopShooting()
    {

        if (_shootingTimer == null) return;
        StopCoroutine(_shootingTimer);

        _shootingTimer = null;

        animator.SetBool("isShooting", false);
    }

    private IEnumerator ShootingTimer()
    {
        while (true)
        {
            Instantiate(bulletPrefab, _shootingPoint.position, Quaternion.identity, null);
            yield return new WaitForSeconds(_reloadingTime);
        }
    }
}
