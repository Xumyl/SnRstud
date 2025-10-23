using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;

public class TeamPickUp : MonoBehaviour
{
    [Header("Coin")]
    [SerializeField] private float _coinCounter;
    [SerializeField] private TMP_Text _coinTextCounter;

    [Header("Bullet Timer")]
    [SerializeField] private Image _bulletTimerFill;
    [SerializeField] private Image _bulletImage;
    [SerializeField] private List<Sprite> _bulletType;

    private Coroutine _timerCoroutine;

    static public TeamPickUp instance;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        _bulletTimerFill.gameObject.SetActive(false);
        _bulletImage.sprite = _bulletType[0];
    }

    #region Coin

    public void CoinPickUp(float value)
    {
        _coinCounter += value;
        CoinInterfaceRefresh();
    }

    private void CoinInterfaceRefresh()
    {
        _coinTextCounter.text = _coinCounter.ToString();
    }

    #endregion

    #region Bullet Timer

    public void StartVisualTimer(float timer, string type)
    {
        switch (type)
        {
            case "red":
                _bulletImage.sprite = _bulletType[1];
                break;
            case "blue":
                _bulletImage.sprite = _bulletType[2];
                break;
        }

        if (_timerCoroutine != null)
        {
            StopCoroutine(_timerCoroutine);
        }

        _timerCoroutine = StartCoroutine(UpdateFill(timer));
    }

    IEnumerator UpdateFill(float timer)
    {
        _bulletTimerFill.gameObject.SetActive(true);
        float timePassed = 0f;

        while (timePassed < timer)
        {
            timePassed += Time.deltaTime;
            _bulletTimerFill.fillAmount = 1 - (timePassed / timer);
            yield return null;
        }

        _bulletImage.sprite = _bulletType[0];
        _bulletTimerFill.gameObject.SetActive(false);

    }

    #endregion
}
