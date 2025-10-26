using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RandomEvents : MonoBehaviour
{ 
    [SerializeField] private AudioSource _source;
[SerializeField]private AudioClip _audioClip;  
[SerializeField]private TMP_Text _textEvents;
[SerializeField]private int _coldownEvent;
[SerializeField]private Image _image;
[SerializeField]private Wave _wave;
[SerializeField]private GameManager _gameManager;
private void Start()
{
    StartCoroutine(CorutineEvent());
}

private IEnumerator CorutineEvent()
{
  while (true)
  { 
      StartCoroutine(CorutineEventVisual()); 
      yield return new WaitForSeconds(_coldownEvent); 
      yield return StartCoroutine(CorutineEventDoTask());
  }
}

private IEnumerator CorutineEventVisual()
{
    for (float i = 0; i < _coldownEvent; i += Time.deltaTime)
    {
        _image.fillAmount = i / _coldownEvent;
        yield return null;
    }
}

private IEnumerator CorutineEventDoTask()
{
    _source.PlayOneShot(_audioClip);
    StartCoroutine(CorutineTextWrite(PickFade()));
    yield return null;
}

private IEnumerator CorutineTextWrite(string text)
{
    _textEvents.text = "";
    for (int i = 0; i < text.Length; i++)
    {
        _textEvents.text += text[i];
        yield return new WaitForSeconds(0.1f);
    }
}

private string PickFade()
{
    string fade;
    int type = Random.Range(0, 3);
    switch (type)
    {
        case 0:
            _wave.SpawnEnemy();
            fade = "In shadows, an enemy shall rise unexpectedly on the map";
            break;
        case 1:
            _gameManager.CreateNewObject(1);
            fade = "A new farmer shall grace your land without cost";
            break;
        case 2:
            _gameManager.CreateNewObject(2);
            fade = "A knight will emerge to alter your fate";
            break;
        case 3:
            _gameManager.KillFarmers(1);
            fade = "A farmer’s breath will fade, shifting the balance";
            break;
        default:
            fade = "Fade don't know";
            break;
    }
    return fade;
}
}
