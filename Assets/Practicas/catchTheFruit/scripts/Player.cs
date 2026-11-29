using UnityEngine;

public class Player : MonoBehaviour
{

    public Rigidbody2D rigidbody2DPlayer;
    public SpriteRenderer spritePlayer;
    public Camera mainCamera;
    public float PlayerSpeed = 5f;
    // public float dash = PlayerSpeed * 3;
    public GameObject bordeIzq;
    public GameObject bordeDer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidbody2DPlayer = GetComponent<Rigidbody2D>();
        spritePlayer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
       
        definirBordesColision();
        
    }

    void FixedUpdate()
    {
       movimiento();
       
    }

    void movimiento()
    {
        float movHorizontal;
        float currentPlayerSpeed = PlayerSpeed;

        if (Input.GetKey(KeyCode.LeftShift))
        {
            currentPlayerSpeed = PlayerSpeed * 3;

        }
        else{
            
            currentPlayerSpeed = PlayerSpeed;

        }

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            spritePlayer.flipX = true;
            movHorizontal= -1f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal * currentPlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            spritePlayer.flipX = false;
            movHorizontal = 1f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal* currentPlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
        else
        {
            movHorizontal = 0f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal* currentPlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
    }

    void definirBordesColision()
    {

        bordeIzq.transform.position = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, mainCamera.nearClipPlane));
        bordeDer.transform.position = mainCamera.ViewportToWorldPoint(new Vector3(1, 0, mainCamera.nearClipPlane));
        
    }
}
