using System.Diagnostics;
using UnityEngine;

public class StatsAtackers : MonoBehaviour
{
    public static StatsAtackers Instance;
    [Header("StatsNow")]
     public int HealthEnemy { get; private set; }
    public int HealthKnight { get; private set; }
    public int BaseFarmer { get; private set; }
    public int StartMoney { get; private set; }
    public double Multiplier { get; private set; }
    [Header("Difficult setting")]
    [Range(1, 3)]
    [SerializeField] private int _difficult;
    [Header("Easy")]
    [SerializeField] private int _healthEnemyEasy = 1;
    [SerializeField] private int _healthKnightEasy = 2;
    [SerializeField] private int _baseFarmerEasy = 1;
    [SerializeField] private int _startMoneyEasy = 5;
    [SerializeField] private double _multiplierEasy = 2;
    [Header("Medium")]
    [SerializeField] private int _healthEnemyMedium = 1;
    [SerializeField] private int _healthKnightMedium = 2;
    [SerializeField] private int _baseFarmerMedium = 1;
    [SerializeField] private int _startMoneyMedium = 5;
    [SerializeField] private double _multiplierMedium = 1.5;
    [Header("Hard")]
    [SerializeField] private int _healthEnemyHard = 1;
    [SerializeField] private int _healthKnightHard = 2;
    [SerializeField] private int _baseFarmerHard = 1;
    [SerializeField] private int _startMoneyHard = 5;
    [SerializeField] private double _multiplierHard = 1;
    [Header("Wave")]
    [SerializeField] private int _wave = 0;
    void Awake()
    {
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
        HealthEnemy = _healthEnemyHard;
        HealthKnight = _healthKnightHard;
        BaseFarmer = _baseFarmerHard;
        StartMoney = _startMoneyHard;
        Multiplier = _multiplierHard;
    }
    private void Medium()
    {
        HealthEnemy = _healthEnemyMedium;
        HealthKnight = _healthKnightMedium;
        BaseFarmer = _baseFarmerMedium;
        StartMoney = _startMoneyMedium;
        Multiplier = _multiplierMedium;
    }
    private void Easy()
    {
        HealthEnemy = _healthEnemyEasy;
        HealthKnight = _healthKnightEasy;
        BaseFarmer = _baseFarmerEasy;
        StartMoney = _startMoneyEasy;
        Multiplier = _multiplierEasy;
    }
}
