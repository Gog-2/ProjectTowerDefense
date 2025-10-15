using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Wave : MonoBehaviour
{
    [Header("Prefab")]
    private List<GameObject> _enemyList = new List<GameObject>();
    [SerializeField] private Enemy _prefabEnemy;
    [Header("Wave info")]
    [SerializeField] private int _wave = 0;
    public int TimerToBeginWaveSecond = 120;
    [Header("Spawn seting")]
    public int EnemyMuch = 2;
    [SerializeField] private int _spawnColdown = 1;
    [SerializeField] private Transform _spawnPos;
    [Header("Connection")]
    [SerializeField] private TMP_Text _counter;
    [SerializeField] private TMP_Text _timer;
    [SerializeField] private HeadShackingAttack _anim;
    [SerializeField] private StatsAtackers _stats;
    private int _minute, _second;
    private float _timerStartWave, _spawnTimer;
    private bool _activeWave = false;
    void Start()
    {
        _timerStartWave = TimerToBeginWaveSecond;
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
            int counter = _enemyList.Count;
            if (EnemyMuch > counter)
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
        }
        _minute = Mathf.FloorToInt(_timerStartWave / 60);
        _second = Convert.ToInt32(_timerStartWave % 60);
        _timer.text = $"{_minute:00}:{_second:00}";
        if (_activeWave && _enemyList.Count == 0)
        {
            _anim.ActiveWaveAnim(false);
            _activeWave = false;
        }
    }
    private void SpawnEnemy()
    {
        Enemy newObject = Instantiate(_prefabEnemy, _spawnPos.transform.position , Quaternion.identity, _spawnPos);
        newObject.Init(_stats.HealthEnemy);
        newObject.EnemyDied += OnEnemyDeathHandler;
        AddInList(newObject.gameObject);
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
        KillEnemy(enemy); 
    }
    public void AddInList(GameObject other)
    {
        _enemyList.Add(other);
        UpdateCounter();
    }
    public void UpdateCounter()
    {
        _counter.text = Convert.ToString(_enemyList.Count);
    }
    public void KillEnemy(GameObject enemy)
    {
        _enemyList.Remove(enemy);
        Destroy(enemy);
        UpdateCounter();
    }
}
