using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Wave : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] private Enemy _prefabEnemy;
    [Header("Wave info")]
    [SerializeField] private int _wave = 0;
    public int TimerToBeginWaveSecond = 120;
    public int EnemyInGame = 0;
    [Header("Spawn seting")]
    public int EnemyMuch = 2;
    [SerializeField] private int _spawnColdown = 1;
    [SerializeField] private Transform _spawnPos;
    [Header("Connection")]
    [SerializeField] private TMP_Text _counter;
    [SerializeField] private TMP_Text _timer;
    [SerializeField] private HeadShackingAttack _anim;
    [SerializeField] private StatsAtackers _stats;
    public GameManager gameManager;
    private int _minute, _second;
    private float _timerStartWave, _spawnTimer;
    private bool _activeWave = false, _canSpawn = true;
    void Start()
    {
        _timerStartWave = TimerToBeginWaveSecond;
        UpdateCounter();
    }
    void Update() 
    {
        if (_timerStartWave > 0)
        {
            _timerStartWave -= Time.deltaTime;
        }
        else
        {
            _timerStartWave = 0f;
            if (EnemyMuch > EnemyInGame && _canSpawn)
            {
                _anim.ActiveWaveAnim(true);
                _activeWave = true;
                _spawnTimer += Time.deltaTime;
                if (_spawnTimer >= _spawnColdown)
                {
                    SpawnEnemy();
                    _spawnTimer = 0;
                }
            }
            else
            {
                _canSpawn = false;
            }
        }
        _minute = Mathf.FloorToInt(_timerStartWave / 60);
        _second = Convert.ToInt32(_timerStartWave % 60);
        _timer.text = $"{_minute:00}:{_second:00}";
        if (_activeWave && EnemyInGame == 0 && _canSpawn == false)
        {
            _anim.ActiveWaveAnim(false);
            _activeWave = false;
            _timerStartWave = TimerToBeginWaveSecond;
            _wave++;
        }
    }
    private void SpawnEnemy()
    {
        if (_prefabEnemy == null) return;
        Enemy newObject = Instantiate(_prefabEnemy, _spawnPos.transform.position , Quaternion.identity, _spawnPos);
        newObject.ParentManager = gameManager;
        newObject.Init(_stats.HealthEnemyAttribute,_stats.EnemySpeedAttribute);
        newObject.EnemyDied += OnEnemyDeathHandler;
        EnemyInGame++;
        UpdateCounter();
    }
    private void OnEnemyDeathHandler(GameObject enemy)
    {
        if (enemy != null)
        {
            Enemy enemyComponent = enemy.GetComponent<Enemy>();
            if (enemyComponent != null)
            {
                enemyComponent.EnemyDied -= OnEnemyDeathHandler;
            }
        }
        KillEnemy(enemy.transform); 
    }
    public void UpdateCounter()
    {
        _counter.text = Convert.ToString(EnemyInGame);
    }
    public void KillEnemy(Transform enemy)
    {
        EnemyInGame--;
        UpdateCounter();
    }
}
