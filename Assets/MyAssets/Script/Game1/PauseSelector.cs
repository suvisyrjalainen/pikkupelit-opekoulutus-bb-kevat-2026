using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.SceneManagement;



public class PauseSelector : MonoBehaviour
{
    public GameObject pauseMenu;
    
    public TMP_Text[] items;

    public Color normalColor = Color.white;
    public Color highlightColor = Color.yellow;

    private int index = 0;

    public FadeController fade; // fade_object tähän

    bool isPaused = false; //Onko pausetettu
    //array for options

    void Start()
    {
        //PauseMenu ei näy
        pauseMenu.SetActive(false);
        //Peli on käynnissä
        Time.timeScale = 1f;
        UpdateColors();
    }

    // Update is called once per frame
    void Update()
    {
        
        // ESC avaa/sulkee pausen
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused) ResumeGame();
            else PauseGame();
        }

        // Älä anna navigointia jos ei pausessa
        if (!isPaused) return;


        if (Input.GetKeyDown(KeyCode.UpArrow))
        {

            //index = (index - 1 + items.Length) % items.Length;
            if(index > 0){
                index -= 1;
            }

            UpdateColors();
        }

        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            //index = (index + 1) % items.Length;
            if(index < items.Length - 1){
                index += 1;
            }
            UpdateColors();
        }

        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
        {
            ActivateItem(index);
        }
        
    }

    void UpdateColors()
    {
        for (int i = 0; i < items.Length; i++)
        {

            if(i==index)
            {
                items[i].color = highlightColor;
            }
            else
            {
                items[i].color = normalColor;
            }

            //Sama voidaan siis kirjoittaa myös näin
            //items[i].color = (i == index) ? highlightColor : normalColor;
        }
    }

    public void ActivateItem(int i)
    {
        Debug.Log("Selected: " + items[i].text);

        if(items[i].text == "Main Menu"){
            Time.timeScale = 1f;
            StartCoroutine(ChangeToMyScene("MainMenu"));
        }
        if(items[i].text == "Resume"){
            ResumeGame();
        }
        else if(items[i].text == "Quit Game"){
            Time.timeScale = 1f;
            StartCoroutine(QuitGame()); 
        }


        
        

    }

    // coroutine joka vaihtaa scenen tumennuksen kanssa
    private IEnumerator ChangeToMyScene(string sceneName)
    {
         fade.FadeIn(); 
         //sekunnin viive ennen scenen vaihtoa
         yield return new WaitForSeconds(fade.fadeDuration);
         SceneManager.LoadScene(sceneName);
    }

    private IEnumerator QuitGame()
    {
         fade.FadeIn(); 
         yield return new WaitForSeconds(1);
         #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
         #else
                Application.Quit();
         #endif
    }


    public void SetIndex(int i)
    {
        index = i;
        UpdateColors();
    }

      void PauseGame()
    {
        isPaused = true;
        index = 0;

        pauseMenu.SetActive(true);
        UpdateColors();

        Time.timeScale = 0f; // 🔴 PELI PAUSEEN
    }

    void ResumeGame()
    {
        isPaused = false;

        pauseMenu.SetActive(false);
        Time.timeScale = 1f; // 🟢 PELI JATKUU
    }

}
