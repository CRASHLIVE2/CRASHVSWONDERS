using UnityEngine;

public class Fruit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float fallingSpeed;
    public Rigidbody2D rigidBody2DFruit;
    public float min_speed = 1f;
    public float max_speed = 5f;
    public GameManager gameManager;
    public Score scriptScore;
    public float fruitScore = 1;
    
    void Start()
    {
        fallingSpeed -= Random.Range(min_speed,max_speed);
        rigidBody2DFruit = GetComponent<Rigidbody2D>();
        scriptScore = FindAnyObjectByType<Score>();
    }

    // Update is called once per frame
    void Update()
    {


    }

    void OnTriggerEnter2D(Collider2D objetoColisionado)
    {

        if (objetoColisionado.CompareTag("Player"))
        {
            scriptScore.sumarPuntaje(fruitScore);
            Destroy(gameObject);
            Debug.Log("Fruit destruido con exito");
            // Debug.Log(gameManager.getScore());
        }

        if (objetoColisionado.CompareTag("Floor"))
        {
            // gameManager.score += 1;
            Destroy(gameObject);
            Debug.Log("Fruit salio de la pantalla");
            // Debug.Log(gameManager.getScore());
        }
        // Debug.Log("Entro al trigger");
    }

    void FixedUpdate()
    {
        fall();

    }
    void fall()
    {
        rigidBody2DFruit.linearVelocity = new Vector2(rigidBody2DFruit.linearVelocity.x, 0);
        rigidBody2DFruit.linearVelocity = new Vector2(rigidBody2DFruit.linearVelocity.x, fallingSpeed);

    }

   
}
