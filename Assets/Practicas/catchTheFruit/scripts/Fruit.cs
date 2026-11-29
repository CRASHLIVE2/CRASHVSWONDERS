using UnityEngine;

public class Fruit : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float fallingSpeed;
    public Rigidbody2D rigidBody2DFruit;
    public float min_speed = 1f;
    public float max_speed = 2f;
    public GameManager gameManager;

    void Start()
    {
        fallingSpeed -= Random.Range(min_speed,max_speed);
        rigidBody2DFruit = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {


    }

    void OnTriggerEnter2D(Collider2D player)
    {
        if (player.CompareTag("Player"))
        {
            // gameManager.score += 1;
            Destroy(gameObject);
            Debug.Log("Destruido con exito");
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
