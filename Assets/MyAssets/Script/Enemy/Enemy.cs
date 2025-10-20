using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Enemy : MonoBehaviour
{
    public delegate void OnEnemyDied(GameObject deadEnemy);
    [SerializeField] private Transform _transform;
    private Transform[] _pathPoints;
    [HideInInspector] public GameManager ParentManager;
    public event OnEnemyDied EnemyDied;
    private Transform _target; 
    [SerializeField] private Rigidbody2D _rb;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;
    public int Damage = 3;
    [SerializeField]private float _speed = 2;
    private  float _updateTimerMovement;
    private int _currentIndex = 0;
    void Start()
    {
        _pathPoints = LVLmanager.GetPath();
        _target = LVLmanager.main.Path[_currentIndex];
    }
    public void Init(int Health, float speed)
    {
        HealthEnemyint = Health;
        HealthVisualGot = Health;
        _speed = speed;
    }
    void OnTriggerEnter(Collider other)
    {
        print("Collided");
        if (other.CompareTag("Knight"))
        {
            print("Colider Work TAG");
            Knight HpKnight = other.GetComponent<Knight>();
            HealthEnemyint -= HpKnight.TakeDamage(HealthEnemyint);
            if (HealthEnemyint <= 0)
            {
                EnemyDied(this.gameObject);
                Destroy(this.gameObject);
            }
        }
    }

    void Update()
    {
        if (_transform == null) return;
        if (_pathPoints == null || _pathPoints.Length == 0) return;
        if (_currentIndex >= _pathPoints.Length) return;
        _transform.position = Vector2.MoveTowards(
            _transform.position, 
            _pathPoints[_currentIndex].position, 
            _speed * Time.deltaTime
        );
        if (Vector2.Distance(_transform.position, _pathPoints[_currentIndex].position) < 0.1f)
        {
            _currentIndex++;
            if (_currentIndex >= _pathPoints.Length)
            {
                ParentManager.KillFarmers(Damage);
                EnemyDied(this.gameObject); 
                Destroy(this.gameObject);
            }
        }
    }
}
