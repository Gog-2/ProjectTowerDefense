using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class Enemy : MonoBehaviour
{
    public delegate void OnEnemyDied(GameObject deadEnemy);
    public event OnEnemyDied EnemyDied; 
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;
    public int Damage = 3;
    public void Init(int Health)
    {
        _healthText.text = Convert.ToString(HealthEnemyint);
        HealthEnemyint = Health;
        HealthVisualGot = Health;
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
}
