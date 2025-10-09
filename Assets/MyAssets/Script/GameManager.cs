using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [Header("Value")]
    [SerializeField]private int _wheat = 0;
    [Header("Wave")]
    [SerializeField] private int _wave = 0;
    [Header("Wheat (1)")] 
    [SerializeField] private int _farmer = 1;
    [SerializeField] private int _farmerPrice = 5;
    [SerializeField] private Object _farmerPrefab;
    [SerializeField] private Quaternion _rotation;
    [SerializeField] private GameObject _farmerPos;
    [SerializeField] private GameObject _farmerPos2;
    private int _queueFarm = 0;
    [SerializeField] private int _farmerBuyColdown = 5;
    [SerializeField] private int _farmColdown = 5;
    [Header("Wheat UI")] 
    [SerializeField] private Image _farmColdownFilld;
    [SerializeField] private Image _farmColdownFilldPlant;
    [SerializeField] private TMP_Text _Wheat;
    [SerializeField] private Image _FarmerbuyFilld;
    [Header("Knight (2)")]
    [SerializeField] private int _knight = 0;
    [SerializeField] private int _knightPrice = 0;
    private int _queueKnight = 0;
    [SerializeField] private int _knightbuyColdown = 5;
    [Header("Knight UI")]
    [SerializeField] private Image _knightFilldBuy;
    
    
    private float _timerGame = 0f, _timerFarmAndPaid = 0f, _timerColdownFarm = 0f, _timerColdownKnight = 0f;

    void Start()
    { 
    }
    public void Update()
    {
        _Wheat.text = _wheat.ToString();
        _timerGame += Time.deltaTime;
        _timerFarmAndPaid  += Time.deltaTime;
        Farm();
        Coldown();
    
    }

    private void Farm()
    {
        _farmColdownFilld.fillAmount = _timerFarmAndPaid / _farmColdown;
        _farmColdownFilldPlant.fillAmount = _timerFarmAndPaid / _farmColdown;
        if (_timerFarmAndPaid >= _farmColdown)
        {
            _wheat += _farmer;
            _wheat -= _knight;
            if (_wheat <= 0 || _wheat == _knight)
            {
                if (_knight == 1)
                    _knight--;
                else
                    _knight /= _farmer;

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
                    _timerColdownFarm = 0f;
                    _wheat -= _farmerPrice;
                    _queueFarm++;
                } 
                return;
            case 2:
                if (_knightPrice <= _wheat)
                {
                    Debug.Log($"Transaction knight succeed: {_wheat} - {_knightPrice} = {_wheat - _knightPrice}");
                    _timerColdownKnight = 0f;
                    _wheat -= _knightPrice;
                    _queueKnight++;
                } 
                return;
        }
    }

    private void Coldown()
    {
        if (_queueKnight >= 1)
        {
            _timerColdownKnight += Time.deltaTime;
            _knightFilldBuy.fillAmount = _timerColdownKnight / _knightbuyColdown;
            if (_timerColdownKnight >= _knightbuyColdown)
            {
                _knight++;
                _queueKnight--;
                _timerColdownKnight = 0f;
            }
        }

        if (_queueFarm >= 1)
        {
            _timerColdownFarm += Time.deltaTime;
            _FarmerbuyFilld.fillAmount = _timerColdownFarm / _farmerBuyColdown;
            if (_timerColdownFarm >= _farmerBuyColdown)
            {
                _farmer++;
                Vector2 rnd = new Vector2(Random.Range(_farmerPos.transform.position.x, _farmerPos2.transform.position.x), Random.Range(_farmerPos.transform.position.y, _farmerPos2.transform.position.y));
                Instantiate(_farmerPrefab,rnd ,_rotation,_farmerPos.transform);
                _queueFarm--;
                _timerColdownFarm = 0f;
            }
        }
    }
}
