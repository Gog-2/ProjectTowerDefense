using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Enemy : MonoBehaviour
{
    public delegate void OnEnemyDied(GameObject deadEnemy);
    public event OnEnemyDied EnemyDied;
    private MovementService _movementService;
    private Transform _target;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;
    public int Damage = 3;
    public float Speed = 2;
    [SerializeField] private float _updateMovement =2f,_updateTarget = 1f;
    private  float _updateTimerMovement, _updateTimerTarget;
    
    public void Init(int Health,MovementService service)
    {
        _movementService = service;
        _healthText.text = Convert.ToString(HealthEnemyint);
        HealthEnemyint = Health;
        HealthVisualGot = Health;
        _movementService.TakeStats(this.transform, Speed);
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
            }
        }
    }

    private void Update()
    {
        _updateTimerMovement += Time.deltaTime;
        _updateTimerTarget += Time.deltaTime;
        if (_updateTimerTarget > _updateTarget)
        {
            _target = _movementService.SetTarget(3);  
        }
        if (_updateTimerMovement > _updateMovement)
        {
            _movementService.Move(_target);    
        }

    }
}
