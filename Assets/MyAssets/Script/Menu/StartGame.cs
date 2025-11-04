using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class StartGame : MonoBehaviour
{
    [SerializeField]private TMP_Dropdown _dropdown;
    [SerializeField]private Image _image;
    [SerializeField]private bool _inGame = false;
    public void ChangeSceneButton(int index)
    {
        Time.timeScale = 1;
        if (!_inGame)
        {
            PlayerPrefs.SetInt("Difficult", _dropdown.value + 1);
        }

        StartCoroutine(FadeIN(index));
    }

    private IEnumerator FadeIN(int index)
    {
        for (float i = 0; i <= 1; i += Time.deltaTime)
        {
            _image.color = new Color(255, 255, 255, i);
            yield return null;
        }
        SceneManager.LoadScene(index);
    }
}
