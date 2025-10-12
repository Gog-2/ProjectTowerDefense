using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] GameManager _gameManager;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            DamageHolder damage = other.GetComponent<DamageHolder>();
            _gameManager.KillFarmers(damage.Damage);
            Destroy(other.gameObject);
        } 
    }
}
