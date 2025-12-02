//Shaylin Santana Machuca 2024-0466 -- Estos son los Objetos estaticos que al tocar directamente con la bola dan puntos y mantienen las luces

using UnityEngine;

public class TargetObject : MonoBehaviour
{
    [Header ("Configuración")]
    public int PointsOnHit = 300;

    [Header ("Efectos Visuales/Sonido")]
    public AudioSource audioSource;
    public AudioClip hitSound;
    public SpriteRenderer spriteRenderer; 
    private Color hitColor = Color.green; 
    private Color originalColor;

    private const string ActivatorTag = "Ball";

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start(){
        if (spriteRenderer != null){
            originalColor = spriteRenderer.color;
        }
        if (audioSource == null){
            audioSource = GetComponent<AudioSource>();
        }
        
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        
        if (collision.gameObject.CompareTag(ActivatorTag)){
            
            if (Score.Instance != null){
                Score.Instance.AddScore(PointsOnHit);
            }

            if (audioSource != null && hitSound != null){
                audioSource.PlayOneShot(hitSound);
            }
            
            if (spriteRenderer != null){
                StartCoroutine(FlashTarget());
            }
        }
    }
    public System.Collections.IEnumerator FlashTarget(){
        spriteRenderer.color = hitColor;
        yield return new WaitForSeconds(0.08f); // Un flash un poco más largo que el Bumper
        spriteRenderer.color = originalColor;
    }

    // Update is called once per frame
    void Update(){
        
    }
}

