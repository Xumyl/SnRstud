using UnityEngine;

public class GolemSpawn : MonoBehaviour
{
    [SerializeField] private float _randomHorizontalPosition;

    void Start()
    {
        float newRandom = Random.Range(-_randomHorizontalPosition, _randomHorizontalPosition);

        transform.Rotate(0, 215, 0);
        transform.position = new Vector3 (newRandom, transform.position.y, transform.position.z);
    }

}
