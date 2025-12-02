//Shaylin Santana Machuca 2024-0466 -- Bumper, hacen rebotar la bola segú sea el impacto. 

using UnityEngine;

public class Bumper : MonoBehaviour
{
    [Header ("Configuración Bumper")]
    public float BaseBumpForce = 500f;
    public int PointsOnHit= 300;

    [Header ("Efectos Visuales/Sonido")]
    public AudioSource audioSource;
    public AudioClip hitSound; 
    public SpriteRenderer spriteRenderer;
    private Color hitColor = Color.yellow;
    private Color originalColor; 

    private const string ActivatorTag = "Ball";

    public Color HitColor { get => hitColor; set => hitColor = value; }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start() {
        if (audioSource ==null) {
            audioSource = GetComponent <AudioSource> ();
        }
        if (spriteRenderer != null) {
            originalColor = spriteRenderer.color;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision) {
        if (collision.gameObject.CompareTag(ActivatorTag))
        {
            Rigidbody2D ballRb = collision.gameObject.GetComponent<Rigidbody2D>();
            if (ballRb != null) {
                //Dirección del Rebote
                Vector2 impactNormal = collision.GetContact(0).normal;
                Vector2 bumpDirection = impactNormal;

                //Fuerza de Rebote
                ballRb.AddForce(bumpDirection * BaseBumpForce, ForceMode2D.Impulse);
            }

            if (Score.Instance != null){
                    Score.Instance.AddScore(PointsOnHit);
            }

            if (audioSource != null && hitSound != null){
                    audioSource.PlayOneShot(hitSound);
            }

            if (spriteRenderer != null){
                    StartCoroutine(FlashBumper());
            }

        System.Collections.IEnumerator FlashBumper(){
        spriteRenderer.color = HitColor;

        // Espera un pequeño tiempo (0.05 segundos)
        yield return new WaitForSeconds(0.05f); 
        spriteRenderer.color = originalColor;
        }
        }
    }
    // Update is called once per frame
    void Update(){
        
    }
}

