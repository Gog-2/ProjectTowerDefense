using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class HealthEnemy : MonoBehaviour
{
    private StatsAtackers _stastAttackes;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;

    void Awake()
    {
        HealthEnemyint = _stastAttackes.HealthEnemy;
        HealthVisualGot = _stastAttackes.HealthEnemy;
        _healthText.text = Convert.ToString(HealthEnemyint);
    }
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Knight"))
        {
            HealthKnight HpKnight = other.GetComponent<HealthKnight>();
            HealthEnemyint -= HpKnight.TakeDamage(HealthEnemyint);
            _healthText.text = Convert.ToString(HealthEnemyint);
            _fillHp.fillAmount = HealthVisualGot / HealthEnemyint;
            if (HealthEnemyint <= 0)
            {
                Destroy(gameObject);
            }
        }
    }
}
