using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArchController : MonoBehaviour
{
    [SerializeField] private List<GameObject> _arches = new List<GameObject>();

    [SerializeField] private Transform _leftArchPoint;
    [SerializeField] private Transform _rightArchPoint;

    [SerializeField] private GameObject _archPrefab;

    private Coroutine _archActivatedDelay;

    private Arch _activatedArch;

    private void Start()
    {
        int random = Random.Range(0, 3);


        switch (random)
        {
            case 0:
                SpawnArch(_leftArchPoint);
                SpawnArch(_rightArchPoint);
                break;
            case 1:
                SpawnArch(_leftArchPoint);
                break;
            case 2:
                SpawnArch(_rightArchPoint);
                break;

        }
    }

    private void SpawnArch(Transform position)
    {
        GameObject newArch = Instantiate(_archPrefab, position.position, Quaternion.identity, transform);
        newArch.transform.GetChild(0).GetComponent<Arch>().archController = this;
        _arches.Add(newArch);
    }

    public void ArchActivated(Arch arch)
    {
        if (_archActivatedDelay == null)
        {
            _archActivatedDelay = StartCoroutine(ArchActivatedDelay());

            _activatedArch = arch;
        }
    }

    public IEnumerator ArchActivatedDelay()
    {

        yield return new WaitForSeconds(0.1f);

        TeamController.instance.ChangeSoldierCount(_activatedArch.soldiers);

        foreach (GameObject arch in _arches)
        {
            Destroy(arch);
        }

        Destroy(gameObject);
    }
}
