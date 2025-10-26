using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private Magic _magic;
    [SerializeField] private Wave _wave;
    [SerializeField] private TMP_Text _timerText;
    [Header("Wheat (1)")]
    private int _wheat = 0;
    private List<GameObject> _listFarmers = new List<GameObject>();
    [SerializeField] private int _farmer = 0;
    [SerializeField] private int _farmerPrice = 5;
    [SerializeField] private GameObject _farmerPrefab;
    [SerializeField] private Transform _farmerPos;
    [SerializeField] private Transform _farmerPosMax;
    private int _queueFarm = 0;
    public float FarmerBuyColdown { get; set; }
    [SerializeField] private int _farmColdown = 5;
    [Header("Wheat UI")]
    [SerializeField] private Image _farmColdownFilld;
    [SerializeField] private Image _farmColdownFilldPlant;
    [SerializeField] private TMP_Text _wheatText;
    [SerializeField] private TMP_Text _earnHowMuch;
    [SerializeField] private Image _farmerbuyFilld;
    [Header("Knight (2)")]
    [SerializeField] private int _knight = 0;
    [SerializeField] private Knight _knightPrefab;
    [SerializeField] private Transform _knightPos;
    [SerializeField] private int _knightPrice = 0;
    [SerializeField] private List<GameObject> _knightList = new List<GameObject>();
    [SerializeField] private AudioClip _knightSoundSpawn;
    [SerializeField] private AudioClip _knightSoundDeath;
    private int _queueKnight = 0;
    public float KnightbuyColdown { get; set; }
    [Header("Knight UI")]
    [SerializeField] private Image _knightFilldBuy;
    [Header("Priest (4)")]
    [SerializeField] private Image _ipriestFilldBuy;
    [SerializeField] private int _priest = 0;
    [SerializeField] private int _priestPrice = 5;
    [SerializeField] private GameObject _priestPrefab;
    [SerializeField] private Transform _priestPos;
    [SerializeField] private Transform _priestPosMax;
    [SerializeField] private float _priestColdown = 5;
    private int _queuePriest = 0;
    
    private float _timerGame = 0f, _timerFarmAndPaid = 0f, _timerColdownFarm = 0f, _timerColdownKnight = 0f, _timerColdownPriest = 0;

    void Start()
    {
        for (int i = 0; i <= StatsAtackers.Instance.BaseFarmerAttribute; i++)
         {   
        CreateNewObject(1);
        }
        _wheat = StatsAtackers.Instance.StartMoneyAttribute;
        _wheatText.text = $"{_wheat}";
        UpdateCoefficient();
        KnightbuyColdown = 5f;
        FarmerBuyColdown = 5f;
    }

    public void Update()
    {
        _timerGame += Time.deltaTime;
        TimerGame();
        _timerFarmAndPaid += Time.deltaTime;
        Farm();
        Coldown();
    
    }

    private void Farm()
    {
        _farmColdownFilld.fillAmount = _timerFarmAndPaid / _farmColdown;
        _farmColdownFilldPlant.fillAmount = _timerFarmAndPaid / _farmColdown;
        if (_timerFarmAndPaid >= _farmColdown)
        {
            _wheat += Convert.ToInt32(_farmer * StatsAtackers.Instance.MultiplierAttribute);
            MagicGiveMoney();
            _wheat -= _knight;
            _wheatText.text = $"{_wheat}";
            if (_wheat <= 0 )
            {
                if (_knight == 1)
                {
                    KillKnight(1);
                    _knight = _knightList.Count;
                }
                else
                {
                    KillKnight(_knight / Math.Abs(_wheat));
                    _knight = _knightList.Count;
                }

            }
            _timerFarmAndPaid = 0f;
        }
    }
    public void Buy(int TypeBuy)
    {
        switch (TypeBuy)
        {
            case 1:
                if (_farmerPrice <= _wheat)
                {
                    Debug.Log($"Transaction farmer succeed: {_wheat} - {_farmerPrice} = {_wheat - _farmerPrice}");
                    if (_queueFarm == 0) _timerColdownFarm = 0f;
                    _wheat -= _farmerPrice;
                    _queueFarm++;
                    _wheatText.text = $"{_wheat}";
                }
                return;
            case 2:
                if (_knightPrice <= _wheat)
                {
                    Debug.Log($"Transaction knight succeed: {_wheat} - {_knightPrice} = {_wheat - _knightPrice}");
                    if (_queueKnight == 0) _timerColdownKnight = 0f;
                    _wheat -= _knightPrice;
                    _queueKnight++;
                    _wheatText.text = $"{_wheat}";
                }
                return;
            case 4:
                if (_priestPrice <= _wheat)
                {
                    Debug.Log($"Transaction prient succeed: {_wheat} - {_priestPrice} = {_wheat - _priestPrice}");
                    if (_queuePriest == 0) _timerColdownPriest = 0f;
                    _wheat -= _priestPrice;
                    _queuePriest++;
                    _wheatText.text = $"{_wheat}";
                }
                return;
        }
    }

    private void Coldown()
    {
        if (_queueKnight >= 1)
        {
            _timerColdownKnight += Time.deltaTime;
            _knightFilldBuy.fillAmount = _timerColdownKnight / KnightbuyColdown;
            if (_timerColdownKnight >= KnightbuyColdown)
            {
                UpdateCoefficient();
                CreateNewObject(2);
                _queueKnight--;
                _timerColdownKnight = 0f;
            }
        }

        if (_queueFarm >= 1)
        {
            _timerColdownFarm += Time.deltaTime;
            _farmerbuyFilld.fillAmount = _timerColdownFarm / FarmerBuyColdown;
            if (_timerColdownFarm >= FarmerBuyColdown)
            {
                UpdateCoefficient();
                CreateNewObject(1);
                _queueFarm--;
                _timerColdownFarm = 0f;
            }
        }

        if (_queuePriest >= 1)
        {
            _timerColdownPriest += Time.deltaTime;
            _ipriestFilldBuy.fillAmount = _timerColdownPriest / _priestColdown;
            if (_timerColdownPriest >= _priestColdown)
            {
                CreateNewObject(4);
                _queuePriest--;
                _timerColdownPriest = 0f;
            }
            
        }
    }
    public void CreateNewObject(int index)
    {
        Vector2 random = new Vector2(UnityEngine.Random.Range(_farmerPos.transform.position.x, _farmerPosMax.transform.position.x), UnityEngine.Random.Range(_farmerPos.transform.position.y, _farmerPosMax.transform.position.y));
        switch (index)
        {
            case 1:
                GameObject newObject = Instantiate(_farmerPrefab, random, Quaternion.identity, _farmerPos);
                _farmer++;
                AddNewObject(newObject);
                UpdateCoefficient();
                break;
            case 2:
                _audioSource.PlayOneShot(_knightSoundSpawn);
                Knight newObject2 = Instantiate(_knightPrefab,_knightPos);
                newObject2.Init(StatsAtackers.Instance.HealthKnightAttribute);
                _knightList.Add(newObject2.gameObject);
                newObject2.KnightDied += () => OnKnightDeathHandler(newObject2);
                _knight++;
                UpdateCoefficient();
                break;
            case 4:
                Vector2 rando2 = new Vector2(UnityEngine.Random.Range(_priestPos.transform.position.x, _priestPosMax.transform.position.x), UnityEngine.Random.Range(_priestPos.transform.position.y, _priestPosMax.transform.position.y));
                Instantiate(_priestPrefab, rando2, Quaternion.identity, _priestPos);
                _priest++;
                break;
        }
    }
    private void AddNewObject(GameObject newObj)
    {

        _listFarmers.Add(newObj);
    }
    public void KillFarmers(int Damage)
    {
        if (_farmer <= Damage)
        {
            _wave.DeadSceeen();
        }
        else
        {
            for (int i = 0; i < Damage; i++)
            {
                Destroy(_listFarmers[0]);
                _listFarmers.RemoveAt(0);
            }
        }
    }
    public void UpdateCoefficient()
    {
        _earnHowMuch.text = $"{_farmer * StatsAtackers.Instance.MultiplierAttribute - _knight} (x{StatsAtackers.Instance.MultiplierAttribute})";
                if (_farmer * StatsAtackers.Instance.MultiplierAttribute - _knight < 0)
                    _earnHowMuch.color = Color.red;
                else
                    _earnHowMuch.color = Color.green;
    }
    private void OnKnightDeathHandler(Knight deadKnight)
    {
        _audioSource.PlayOneShot(_knightSoundDeath);
        _knightList.Remove(deadKnight.gameObject);
        _knight--;
        UpdateCoefficient();
    }

    private void KillKnight(int Damage)
    {
        for (int i = 0; i < Damage; i++)
        {
            if (_knightList.Count <= 0) return;
            Destroy(_knightList[0]);
            _knightList.RemoveAt(0);
        }
    }

    private void MagicGiveMoney()
    {
        _magic.Earn(_priest);
    }

    private void TimerGame()
    {
        int _minute = Mathf.FloorToInt(_timerGame / 60);
        int _hour = Mathf.FloorToInt(_timerGame / 3600);
        int _second = Convert.ToInt32(_timerGame % 60);
        _timerText.text = $"{_hour:00}:{_minute:00}:{_second:00}";
    }
}
