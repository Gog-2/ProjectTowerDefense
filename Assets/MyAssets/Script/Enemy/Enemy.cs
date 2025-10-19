using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Enemy : MonoBehaviour
{
    public delegate void OnEnemyDied(GameObject deadEnemy);
    [SerializeField] private RectTransform _rectTransform;
    private Transform[] _pathPoints;
    [HideInInspector] public GameManager ParentManager;
    public event OnEnemyDied EnemyDied;
    private Transform _target; 
    [SerializeField] private Rigidbody2D _rb;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;
    public int Damage = 3;
    private float _speed = 2;
    private  float _updateTimerMovement;
    private int _currentIndex = 0;
    void Start()
    {
        _rectTransform = GetComponent<RectTransform>();
        _pathPoints = LVLmanager.GetPath();
        _target = LVLmanager.main.Path[_currentIndex];
    }
    public void Init(int Health, float speed)
    {
        _healthText.text = Convert.ToString(HealthEnemyint);
        HealthEnemyint = Health;
        HealthVisualGot = Health;
        _speed = speed;
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knight"))
        {
            Knight HpKnight = other.GetComponent<Knight>();
            HealthEnemyint -= HpKnight.TakeDamage(HealthEnemyint);
            _healthText.text = Convert.ToString(HealthEnemyint);
            _fillHp.fillAmount = HealthVisualGot / HealthEnemyint;
            if (HealthEnemyint <= 0)
            {
                EnemyDied(this.gameObject);
                Destroy(this.gameObject);
            }
        }
    }

    void Update()
    {
        if (_rectTransform == null) return;
        if (_pathPoints == null || _pathPoints.Length == 0) return;
        if (_currentIndex >= _pathPoints.Length) return;
        _rectTransform.position = Vector2.MoveTowards(
            _rectTransform.position, 
            _pathPoints[_currentIndex].position, 
            _speed * Time.deltaTime
        );
        if (Vector2.Distance(_rectTransform.position, _pathPoints[_currentIndex].position) < 0.1f)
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
