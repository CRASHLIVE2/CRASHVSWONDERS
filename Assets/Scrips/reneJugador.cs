using UnityEngine;
using Unity.VisualScripting;
using UnityEngine.Rendering;
using UnityEngine.Tilemaps;

public class reneJugador : MonoBehaviour
{

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Rigidbody2D rigidbody2DPlayer;
    public float PlayerSpeed = 5f;
    //public Vector2 vector2Player = new Vector2(4,8);
    public float impulsoSalto = 500f;

    void Start()
    {
        rigidbody2DPlayer = GetComponent<Rigidbody2D>();

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void FixedUpdate()
    {
       movimiento();
       saltar();
    }

    void movimiento()
    {
        float movHorizontal;
        if (Input.GetKey(KeyCode.LeftArrow))
        {
            movHorizontal= -1f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal * PlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
        else if (Input.GetKey(KeyCode.RightArrow))
        {
            movHorizontal = 1f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal* PlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
        else
        {
            movHorizontal = 0f;
            rigidbody2DPlayer.linearVelocity = new Vector2( movHorizontal* PlayerSpeed,rigidbody2DPlayer.linearVelocity.y);
        }
    }

    void saltar()
    {
        

        if(Input.GetKeyDown(KeyCode.Space))
        {
            rigidbody2DPlayer.AddForceY(impulsoSalto);
        }

    }
}
