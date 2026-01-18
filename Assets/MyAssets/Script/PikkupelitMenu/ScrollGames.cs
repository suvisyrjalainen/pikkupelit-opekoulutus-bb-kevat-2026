using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class ScrollGames : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject[] levels;

    public float levelWidth = 20f; // kuinka paljon tasot voivat liikkua
    private int currentIndex = 0;

    // koordinatit ja positions
    private Vector3 centerPos;
    private Vector3 rightPos;
    private Vector3 leftPos;

    public float moveSpeed = 10f; 
    private bool isMoving = false;

    public FadeController fade; // fade_object tähän
    

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // laitetaan alku positiot
        rightPos = new Vector3(levelWidth, -2, 0);
        leftPos = new Vector3(-levelWidth, -2, 0);
        centerPos = new Vector3(0, -2, 0);

        // laitetaan kaikki muut tasot piilon paitsi nykyinen taso
        for (int i = 0; i < levels.Length; i++)
        {
            if (i == 0)
            {
                levels[i].transform.position = centerPos;
                levels[i].SetActive(true);
            }
            else
            {
                // muut tasot piilotetaan tai laitetaan niitä kauaksi
                levels[i].transform.position = leftPos; 
                levels[i].SetActive(false); 
            }
         }
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isMoving){
            return;
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            // kotsotaan onko seuraava elementiä levels taulukossa
            if (currentIndex < levels.Length - 1)
            {
                StartCoroutine(SwitchSlide(currentIndex, currentIndex + 1, false));
                currentIndex++;
             }
        }

        // liikkuminen vasemalle
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            // kotsotaan onko seuraava elementiä levels taulukossa
            if (currentIndex > 0)
            {
                StartCoroutine(SwitchSlide(currentIndex, currentIndex - 1, true));
                    currentIndex--;
            }
        }

        else if (Input.GetKeyDown(KeyCode.Return))
        {
            Debug.Log(currentIndex);
            if(currentIndex == 0){
                 StartCoroutine(ChangeScene("Game1"));
            }
        }
        
    }

    IEnumerator SwitchSlide(int oldIndex, int newIndex, bool moveRight)
    { 
        isMoving = true;

        GameObject oldSprite = levels[oldIndex];
        GameObject newSprite = levels[newIndex];

        // taso joka tulee sauraavaksi
        newSprite.SetActive(true);

        // Tarkistetaan siirretäänkö vanha target oikealle  vai vasemmalle
        // Jos moveRight == True niin oldTarget = rightPos, muuten leftPos
        Vector3 oldTarget = moveRight ? rightPos : leftPos;

        //Jos moveRight == True niin otetaansiirretään uusi elementti vasemmalta, muuten oikealta
        Vector3 startPosForNew = moveRight ? leftPos : rightPos;

        newSprite.transform.position = startPosForNew;
        

        // animaatio
        while (Vector3.Distance(newSprite.transform.position, centerPos) > 0.01f)
        {
            oldSprite.transform.position = Vector3.MoveTowards(oldSprite.transform.position, oldTarget, moveSpeed * Time.deltaTime);

            newSprite.transform.position = Vector3.MoveTowards(newSprite.transform.position, centerPos, moveSpeed * Time.deltaTime);

            yield return null; 
        }

        // laitetaan elementi keskelle
        newSprite.transform.position = centerPos;
        oldSprite.transform.position = oldTarget;

        // laitetaan jälkeinen taso piilon
        oldSprite.SetActive(false);

        // animaatio on ohi
        isMoving = false;
    }

     // coroutine jolla siirrytään tasolle
    private IEnumerator ChangeScene(string levelName) 
    {
        fade.FadeIn();
        yield return new WaitForSeconds(1);
        SceneManager.LoadScene(levelName);
    }
}
