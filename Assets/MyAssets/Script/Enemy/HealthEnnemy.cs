using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class HealthEnemy : MonoBehaviour
{
    private Wave _wave;
    [SerializeField] private TMP_Text _healthText;
    [SerializeField] private Image _fillHp;
    public int HealthEnemyint = 1;
    public int HealthVisualGot = 1;
     void Awake()
    {
        _wave = FindObjectOfType<Wave>();
    }
    public void Init(int Health)
    {
        _healthText.text = Convert.ToString(HealthEnemyint);
        HealthEnemyint = Health;
        HealthVisualGot = Health;
        _wave.AddInList(this.gameObject);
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
                _wave.KillEnemy(this.gameObject);
            }
        }
    }
}
