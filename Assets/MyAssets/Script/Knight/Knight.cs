using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Knight : MonoBehaviour
{
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private Transform _transform;
    private Transform[] _pathPoints;
    private Transform _target; 
    private StatsAtackers _stastAttackes;
    [SerializeField]private int _health = 2;
    public int HealthVisualMax = 1;
    private int _currentIndex = 0;
    public event Action KnightDied;
    void Start()
    {
        _pathPoints = LVLmanager.GetPath();
        _target = LVLmanager.main.Path[_currentIndex];
        _currentIndex = LVLmanager.main.Path.Length - 1;
    }

    public void Init(int Health)
    {
        _health = Health;
        HealthVisualMax = Health;
    }
    public int TakeDamage(int damageFromEnemy)
    {
        int damageBeforeDeath = _health;
        if (damageFromEnemy >= _health)
        {
            KnightDied();
            Destroy(gameObject);
            return damageBeforeDeath;
        }
        _health -= damageFromEnemy;
        return damageFromEnemy;
    }
    void Update()
    {
        if (_transform == null) return;
        if (_pathPoints == null || _pathPoints.Length == 0) return;
        if (_currentIndex >= _pathPoints.Length) return;
        if (_currentIndex < 0) return;
        _transform.position = Vector2.MoveTowards(
            _transform.position, 
            _pathPoints[_currentIndex].position, 
            20 * Time.deltaTime
        );
        if (Vector2.Distance(_transform.position, _pathPoints[_currentIndex].position) < 0.1f)
        {
            _currentIndex--;

        }
    }
}