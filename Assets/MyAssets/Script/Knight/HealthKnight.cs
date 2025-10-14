using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class HealthKnight : MonoBehaviour
{
    private StatsAtackers _stastAttackes;
    public int Health = 1;
    public int HealthVisualMax = 1;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;

    void Awake()
    {
        Health = _stastAttackes.HealthKnight;
        HealthVisualMax = _stastAttackes.HealthKnight;
        _healthText.text = Convert.ToString(Health);
    }
    public int TakeDamage(int Damage)
    {
        if (Damage >= Health)
        {
            Destroy(gameObject);
            return Health;
        }
        else
        {
            _fillHp.fillAmount = HealthVisualMax / Health;
            Health -= Damage;
            return 99999;
        }
    }
}
