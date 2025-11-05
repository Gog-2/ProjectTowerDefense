using UnityEngine;

public class LVLmanager : MonoBehaviour
{
    public static LVLmanager main;
    public Transform Main;
    public Transform[] Path;
    private void Awake()
    {
        if (main != null && main != this)
        {
            Destroy(gameObject);
            return;
        }
        main = this;
    }
    public static Transform[] GetPath()
    {
        if (main == null)
        {
            Debug.LogError("LVLmanager не инициализирован!");
            return new Transform[0];
        }
        return main.Path;
    }
}
