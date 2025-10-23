using UnityEngine;
using System.Collections.Generic;

public class TriggerZone : MonoBehaviour
{
    public List<Collider> collidersInZone;

    [SerializeField] private TeamController _teamController;

    public static TriggerZone instance;

    private void Awake()
    {
        instance = this;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!collidersInZone.Contains(other))
        {
            collidersInZone.Add(other);
            _teamController.CheckShooting();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (collidersInZone.Contains(other))
        {
            collidersInZone.Remove(other);
            _teamController.CheckShooting();
        }
    }

    public void RemoveEnemyCollider(Collider enemyCollider)
    {
        if (collidersInZone.Contains(enemyCollider))
        {
            collidersInZone.Remove(enemyCollider);
            _teamController.CheckShooting();
        }
    }
}
