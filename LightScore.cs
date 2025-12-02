//Shaylin Santana Machuca 2024-0466 -- Location que al pasar la luz enciende y apaga y da 100 cada vez que pasa.

using UnityEngine;

public class LightScore : MonoBehaviour
{
    [Header ("Componentes")] 
    public LightScore targetLight;//type of light
    public AudioSource audioSource;
    public AudioClip activationSound;

    [Header ("Puntuación")]
    public int Addpoints = 100;
    private const string ActivatorTag = "Ball";
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other) {
            if (targetLight != null) {
                targetLight.enabled = !targetLight.enabled;
            }
            if (Score.Instance != null) {
                Score.Instance.AddScore(Addpoints);
            }
            if (audioSource != null && activationSound != null) {
                audioSource.PlayOneShot(activationSound);
            }
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
