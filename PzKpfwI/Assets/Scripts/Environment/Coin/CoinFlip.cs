using UnityEngine;

public class CoinFlip : MonoBehaviour
{
    [SerializeField] private Transform coinVisual;
    [SerializeField] private float _offset = 0.5f;

    private void Start()
    {
        float RandomX = Random.Range(-_offset, _offset);
        float RandomZ = Random.Range(-_offset, _offset);

        Vector3 randomOffset = new Vector3(RandomX, 0, RandomZ);

        transform.position += randomOffset;
    }

    private void Update()
    {
        coinVisual.Rotate(0, 1, 0);

        float posY = coinVisual.position.y;

        if (posY >= 360)
        {
            posY = 0;
        }
    }
}
