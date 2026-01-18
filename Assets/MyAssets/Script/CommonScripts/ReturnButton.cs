using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System.Collections;

public class ReturnButton : MonoBehaviour, IPointerClickHandler
{
    public FadeController fade; // fade_object tähän

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Klikkaus toimii");
        StartCoroutine(ChangeToMyScene("MainMenu"));
    }


    private IEnumerator ChangeToMyScene(string sceneName)
    {
         fade.FadeIn(); 
         yield return new WaitForSeconds(fade.fadeDuration);
         SceneManager.LoadScene(sceneName);
    }

}
