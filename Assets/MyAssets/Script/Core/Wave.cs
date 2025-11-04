using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Wave : MonoBehaviour
{
    [Header("Sound Effects")]
    [SerializeField] private AudioSource _source;
    [SerializeField]private AudioClip _audioClip;
    [SerializeField]private AudioClip _deadEnemyClip;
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
    [SerializeField] private TMP_Text _iwave;
    [SerializeField] private TMP_Text _iwaveEnd;
    [SerializeField] private Image _deadScreen;
    [SerializeField] private GameObject _gameOverScreen;
    public bool _deadMode = false;
    public GameManager gameManager;
    private int _minute, _second;
    private float _timerStartWave, _spawnTimer;
    private bool _activeWave = false, _canSpawn = true;
    void Start()
    {
        _timerStartWave = TimerToBeginWaveSecond;
        _iwave.text = $"Wave: {_wave}";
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
            if (_canSpawn)
            {
                _canSpawn = false;
                _anim.ActiveWaveAnim(true);
                _activeWave = true;
                _source.PlayOneShot(_audioClip);
                StartCoroutine(ContinuousSpawnWithCooldown());
            }
        }
        _minute = Mathf.FloorToInt(_timerStartWave / 60);
        _second = Convert.ToInt32(_timerStartWave % 60);
        _timer.text = $"{_minute:00}:{_second:00}";
        if (_activeWave && EnemyInGame == 0 && _canSpawn == false)
        {
            _anim.ActiveWaveAnim(false);
            _activeWave = false;
            _timerStartWave += 5;
            _timerStartWave = TimerToBeginWaveSecond;
            EnemyMuch += 2;
            _canSpawn = true;
            _wave++;
            _iwave.text = $"Wave: {_wave}";
        }
    }
    public void SpawnEnemy()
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
        _source.PlayOneShot(_deadEnemyClip);
        EnemyInGame--;
        UpdateCounter();
    }

    private IEnumerator ContinuousSpawnWithCooldown()
    {
        for (int i = 0; i < EnemyMuch; i++)
        {
            SpawnEnemy();
            yield return new WaitForSeconds(_spawnColdown);
        }
    }

    public void DeadSceeen()
    {
        _gameOverScreen.SetActive(true);
        StartCoroutine(ContinuoDeadScreen());
        _deadMode = true;
    }
    private IEnumerator ContinuoDeadScreen()
    {
        {
            for (float i = 0; i <= 0.5; i += Time.deltaTime) {
                _deadScreen.color = new Color(0, 0, 0, i);
                yield return null;
            }
            _iwaveEnd.text = $"Wave: {_wave}"; 
            Time.timeScale = 0;
        }
    }
}
