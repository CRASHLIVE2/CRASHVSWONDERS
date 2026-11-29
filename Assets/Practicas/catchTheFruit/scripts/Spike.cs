using UnityEngine;

public class Spike : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float fallingSpeed;
    public Rigidbody2D rigidBody2DSpike;
    public float min_speed = 1f;
    public float max_speed = 5f;
    public GameManager gameManager;
    public Life restadorDeVidas;
    public float vidasRestadas = 1;
    
    void Start()
    {
        fallingSpeed -= Random.Range(min_speed,max_speed);
        rigidBody2DSpike = GetComponent<Rigidbody2D>();
        restadorDeVidas = FindAnyObjectByType<Life>();
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {
        if (objetoColisionado.CompareTag("Player"))
        {
            restadorDeVidas.restarVida(vidasRestadas);
            Destroy(gameObject);
            Debug.Log("Spike destruido con exito");
            // Debug.Log(gameManager.getScore());
        }

        if (objetoColisionado.CompareTag("Floor"))
        {
            // gameManager.score += 1;
            Destroy(gameObject);
            Debug.Log("Spike salio de la pantalla");
            // Debug.Log(gameManager.getScore());
        }
        
    }

    void FixedUpdate()
    {
        fall();

    }
    void fall()
    {
        rigidBody2DSpike.linearVelocity = new Vector2(rigidBody2DSpike.linearVelocity.x, 0);
        rigidBody2DSpike.linearVelocity = new Vector2(rigidBody2DSpike.linearVelocity.x, fallingSpeed);

    }

    void destroyCameraOut()
    {
        
    }
    
}
