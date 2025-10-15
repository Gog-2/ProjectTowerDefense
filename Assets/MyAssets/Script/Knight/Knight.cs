using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Knight : MonoBehaviour
{
    public delegate void OnEnemyDiedKnight(GameObject deadEnemy);
    public event OnEnemyDiedKnight KnightDied;
    private StatsAtackers _stastAttackes;
    private TargetSet _targetSet;
    private MovementService _movementService;
    private int _health = 1;
    public float Speed = 2;
    public int HealthVisualMax = 1;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;

    public void Init(int Health,MovementService service)
    {
        _movementService = service;
        _healthText.text = Convert.ToString(HealthVisualMax);
        _health = Health;
        HealthVisualMax = Health;
        _movementService.TakeStats(this.transform, Speed);
    }
    public int TakeDamage(int Damage)
    {
        if (Damage >= _health)
        {
            KnightDied(this.gameObject);
            Destroy(gameObject);
            return _health;
        }
        else
        {
            _fillHp.fillAmount = HealthVisualMax / _health;
            _health -= Damage;
            return 99999;
        }
    }
}
