using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private float _maxHealth;
    [SerializeField] private float _currentHealth;

    [SerializeField] private float _healthRegeneration;
    [SerializeField] private float _regenerationTimer;

    [SerializeField] private Image _healthFillImage;

    private void Start()
    {
        _currentHealth = _maxHealth;
        StartCoroutine(HealthRegeneration());
    }

    private void FixedUpdate()
    {
        _currentHealth = Mathf.Clamp(_currentHealth, 0, _maxHealth);
        _healthFillImage.fillAmount = _currentHealth / _maxHealth;
    }

    public void Damage(float damage)
    {
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            SceneManager.LoadScene(0);
        }
    }

    IEnumerator HealthRegeneration()
    {
        while (true)
        {
            _currentHealth += _healthRegeneration;
            yield return new WaitForSeconds(_regenerationTimer);
        }
    }
}
