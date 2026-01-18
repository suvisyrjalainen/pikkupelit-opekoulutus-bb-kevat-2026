using UnityEngine;

public class RotationEffect : MonoBehaviour
{
    public float angle = 10f; // maksimi kallistumis aste 
    public float speed = 2f;  // animaation nopeus 

    void Update()
    {
        //Tässä käyetään sin-käyrää, jotta saadaan tiltin arvoksi jotain väliltä
        //-10f ja 10f, jos angle = 10f
        //Siniaallon käytöstä kuva 
        // https://www.electronics-tutorials.ws/wp-content/uploads/2024/10/sine-wave.jpg
        float tilt = Mathf.Sin(Time.time * speed) * angle;
        //Tämä kääntää kohdetta z-akselin ympäri tiltin verran
        transform.localRotation = Quaternion.Euler(0, 0, tilt);
    }
}
