using System.Diagnostics;
using UnityEngine;

public class StatsAtackers : MonoBehaviour
{
    public static StatsAtackers Instance;
    [Header("StatsNow")]
     public int HealthEnemyAttribute { get; private set; }
    public int HealthKnightAttribute { get; private set; }
    public int BaseFarmerAttribute { get; private set; }
    public int StartMoneyAttribute { get; private set; }
    public float EnemySpeedAttribute { get; private set; }
    public double MultiplierAttribute { get; private set; }
    [Header("Difficult setting")]
    [Range(1, 3)]
    [SerializeField] private int _difficult;
    [SerializeField] private bool _debugScene = false;
    [Header("Easy")]
    [SerializeField] private int _healthEnemyEasy = 1;
    [SerializeField] private float _enemySpeedEasy = 1.5f; 
    [SerializeField] private int _healthKnightEasy = 2;
    [SerializeField] private int _baseFarmerEasy = 1;
    [SerializeField] private int _startMoneyEasy = 5;
    [SerializeField] private double _multiplierEasy = 2;
    [Header("Medium")]
    [SerializeField] private int _healthEnemyMedium = 1;
    [SerializeField] private float _enemySpeedMedium = 1.5f; 
    [SerializeField] private int _healthKnightMedium = 2;
    [SerializeField] private int _baseFarmerMedium = 1;
    [SerializeField] private int _startMoneyMedium = 5;
    [SerializeField] private double _multiplierMedium = 1.5;
    [Header("Hard")]
    [SerializeField] private int _healthEnemyHard = 1;
    [SerializeField] private float _enemySpeedHard = 1.5f;
    [SerializeField] private int _healthKnightHard = 2;
    [SerializeField] private int _baseFarmerHard = 1;
    [SerializeField] private int _startMoneyHard = 5;
    [SerializeField] private double _multiplierHard = 1;
    void Awake()
    {
        if (!_debugScene)
        {
            _difficult = PlayerPrefs.GetInt("Difficult", 0);
        }
        Instance = this;
        ApplyDifficulty();
    }
    void ApplyDifficulty()
    {
        switch (_difficult)
        {
            case 1: Easy(); break;
            case 2: Medium(); break;
            case 3: Hard(); break;
        }
    }
    private void Hard()
    {
        HealthEnemyAttribute = _healthEnemyHard;
        EnemySpeedAttribute = _enemySpeedHard;
        HealthKnightAttribute = _healthKnightHard;
        BaseFarmerAttribute = _baseFarmerHard;
        StartMoneyAttribute = _startMoneyHard;
        MultiplierAttribute = _multiplierHard;
    }
    private void Medium()
    {
        HealthEnemyAttribute = _healthEnemyMedium;
        EnemySpeedAttribute = _enemySpeedMedium;
        HealthKnightAttribute = _healthKnightMedium;
        BaseFarmerAttribute = _baseFarmerMedium;
        StartMoneyAttribute = _startMoneyMedium;
        MultiplierAttribute = _multiplierMedium;
    }
    private void Easy()
    {
        HealthEnemyAttribute = _healthEnemyEasy;
        EnemySpeedAttribute = _enemySpeedEasy;
        HealthKnightAttribute = _healthKnightEasy;
        BaseFarmerAttribute = _baseFarmerEasy;
        StartMoneyAttribute = _startMoneyEasy;
        MultiplierAttribute = _multiplierEasy;
    }
}
