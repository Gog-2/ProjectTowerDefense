using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GetOutFromFade : MonoBehaviour
{
    [SerializeField]private Image _panel;
    private void Start()
    {
        StartCoroutine(FadeOut());
    }

    private IEnumerator FadeOut()
    {
        for (float i = 1; i >= 0; i -= Time.deltaTime)
        {
            _panel.color = new Color(255, 255, 255, i);
            yield return null;
        }
        _panel.color = new Color(255, 255, 255, 0);
        Destroy(_panel.gameObject);
    }
}
