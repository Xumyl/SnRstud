using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using Unity.VisualScripting;

public class TeamController : MonoBehaviour
{
    [SerializeField] private GameObject _soldierPrefab;
    public List<SoldierManager> soldiers;

    [SerializeField] private Transform _pointsParent;
    [SerializeField] private Transform[] _points;

    [SerializeField] private int _maxSoldierCount;

    [SerializeField] private TriggerZone _triggerZone;

    [SerializeField] private ShootingController _playerShootingController;

    public bool colliderInZone;

    public GameObject bulletPrefabCurrent;
    public GameObject bulletPrefabDefault;

    private Coroutine bulletTimer;

    public static TeamController instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        for (int i = 0; i < _points.Length; i++)
        {
            _points[i] = _pointsParent.GetChild(i);
        }
    }

    public void ChangeSoldierCount(int count)
    {
        if (count > 0)
        {

            for (int i = 0; i < count; i++)
            {
                if (soldiers.Count == _maxSoldierCount) return;
                AddSoldier();
            }
        }
        else
        {
            count *= -1;

            for (int i = 0; i < count; i++)
            {
                RemoveSoldier();
            }
        }
    }

    public void AddSoldier()
    {
        if (soldiers.Count == _maxSoldierCount) return;

        Transform targetForSoldier = _points[soldiers.Count];

        GameObject newSoldier = Instantiate(_soldierPrefab, targetForSoldier.position, Quaternion.identity, null);
        newSoldier.GetComponent<SoldierManager>().Initialize(targetForSoldier);
        newSoldier.GetComponent<ShootingController>().bulletPrefab = bulletPrefabCurrent;

        soldiers.Add(newSoldier.GetComponent<SoldierManager>());
    }

    public void RemoveSoldier()
    {
        if (soldiers.Count == 0) return;
        Destroy(soldiers[soldiers.Count - 1].gameObject);
        soldiers.RemoveAt(soldiers.Count - 1);
    }

    public void CheckShooting()
    {
        if (_triggerZone.collidersInZone.Count > 0)
        {
            colliderInZone = true;
            for (int i = 0; i < soldiers.Count; i++)
            {
                soldiers[i]._shootingController.StartShooting();
            }
            _playerShootingController.StartShooting();
        }
        else
        {
            colliderInZone = false;
            for (int i = 0; i < soldiers.Count; i++)
            {
                soldiers[i]._shootingController.StopShooting();
            }
            _playerShootingController.StopShooting();
        }
    }

    public void SetBullets(GameObject newBullet, float timer, string type)
    {
        bulletPrefabCurrent = newBullet;
        SetBulletToTeam();

        if (bulletTimer != null)
        {
            StopCoroutine(bulletTimer);
        }
        TeamPickUp.instance.StartVisualTimer(timer, type);

        bulletTimer = StartCoroutine(BulletTimer(timer));
    }

    IEnumerator BulletTimer(float timer)
    {
        yield return new WaitForSeconds(timer);
        bulletPrefabCurrent = bulletPrefabDefault;
        SetBulletToTeam();
    }

    private void SetBulletToTeam()
    {
        for (int i = 0; i < soldiers.Count; i++)
        {
            soldiers[i]._shootingController.bulletPrefab = bulletPrefabCurrent;
        }

        _playerShootingController.bulletPrefab = bulletPrefabCurrent;
    }

}
