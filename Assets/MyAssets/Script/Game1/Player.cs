using UnityEngine;

public class Player : MonoBehaviour
{
     public float speed = 8f; //Kuinka nopeasti lautan halutaan liikkuva / painallua
    
    void Update()
    {
        float input = Input.GetAxisRaw("Horizontal"); // Laskee kuinka paljon A/D tai nuolinäppäimiä painettu
        Vector3 pos = transform.position; //Kysytään pelaajan nykyinen sijainti
        pos.x += input * speed * Time.deltaTime; //Lisätään sijaintiin paljonko painettiin oikealle tai vasellamme
        transform.position = pos; //Vaihdetaan tämä lautan uudeksi positioksi
    }
}
