using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class Magic : MonoBehaviour
{
    [Header("Сurrency")] 
    [SerializeField] private int _magic = 0;
    [SerializeField]private TMP_Text _magicText;
    [Header("Knight boost")]
    [SerializeField]private TMP_Text _iknightboostprice;
    [SerializeField]private int _priceBoostKnight = 5;
    [Header("Farmer boost")]
    [SerializeField]private TMP_Text _ifarmerboostprice;
    [SerializeField]private int _priceBoostFarm = 5;
    
    void Start()
    {
       _magicText.text = _magic.ToString();
       _iknightboostprice.text = $"Cost: {_priceBoostKnight}";
       _ifarmerboostprice.text = $"Cost: {_priceBoostFarm}";
    }

    public void BuySpeedBoost(int index)
    {
        switch (index)
        {
            case 1:
                FarmerBoost();
                break;
            case 2:
                KnightBoost();
                break;
            default:
                print("Not Selected");
                break;
        }
    }

    private void FarmerBoost()
    {
        if (_magic < _priceBoostFarm) return;
        if (GameManager.Instance.FarmerBuyColdown < 0.2f)
        {
            _ifarmerboostprice.text = $"Cost: Sold";
            return;
        }
        _priceBoostFarm++;
        _magic -=  _priceBoostFarm;
        GameManager.Instance.FarmerBuyColdown -= 0.2f;
    }

    private void KnightBoost()
    {
        if (_magic < _priceBoostKnight) return;
        if (GameManager.Instance.FarmerBuyColdown < 0.2f)
        {
            _iknightboostprice.text = $"Cost: Sold";
            return;
        }
        _priceBoostKnight++;
        _magic -=  _priceBoostKnight;
        GameManager.Instance.KnightbuyColdown -= 0.2f;  
    }
    public void Earn(int earn)
    {
        _magic += earn;
    }
}
