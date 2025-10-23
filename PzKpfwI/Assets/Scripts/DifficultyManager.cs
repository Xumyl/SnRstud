using System.Collections.Generic;
using UnityEngine;

public class DifficultyManager : MonoBehaviour
{
    public static DifficultyManager Instance { get; private set;}

    public enum DifficultyLevel { Easy, Normal, Hard }
    public DifficultyLevel currentDifficulty = DifficultyLevel.Easy;

    [Header("Modifier Settings")]
    [SerializeField]
    private List<DifficultyModifier> _modifiers = new List<DifficultyModifier>();

    [System.Serializable]
    public class DifficultyModifier
    {
        public DifficultyLevel level;
        [Range(0.1f, 5.0f)] public float healthMultiplier = 1.0f;
        [Range(0.1f, 5.0f)] public float damageMultiplier = 1.0f;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
    }


    public float GetHealthMultiplier()
    {
        return GetMultiplier(currentDifficulty, true);
    }
    public float GetDamageMultiplier()
    {
        return GetMultiplier(currentDifficulty, false);
    }

    private float GetMultiplier(DifficultyLevel level, bool isHealth)
    {
        foreach (var modifier in _modifiers)
        {
            if (modifier.level == level)
            {
                return isHealth ? modifier.healthMultiplier : modifier.damageMultiplier;
            }
        }
        return 1.0f;
    }

    public void SetDifficulty(DifficultyLevel newLevel)
    {
        currentDifficulty = newLevel;
    }


}
