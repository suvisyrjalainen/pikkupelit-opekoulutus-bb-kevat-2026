using UnityEngine;

public class StartMenuController : MonoBehaviour
{
    public FadeController fade; // tähän fade_object
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fade.FadeOut();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
