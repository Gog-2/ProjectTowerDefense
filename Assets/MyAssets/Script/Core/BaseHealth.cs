using UnityEngine;

public class BaseHealth : MonoBehaviour
{
    [SerializeField] GameManager _gameManager;
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy damage = other.GetComponent<Enemy>();
            _gameManager.KillFarmers(damage.Damage);
            Destroy(other.gameObject);
        } 
    }
}
