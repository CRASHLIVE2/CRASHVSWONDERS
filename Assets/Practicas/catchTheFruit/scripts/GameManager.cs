using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first
    // execution of Update after the MonoBehaviour is created
    public float gameTime;
    public float spawnTimeFruit;
    public float spawnTimeSpike;
    public float fruitCooldown = 5f;
    public float spikeCooldown;
    public float score = 0;
    public GameObject fruit;
    public Camera mainCamera;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        gameTime += Time.deltaTime;
        spawnTimeFruit += Time.deltaTime;
        spawnTimeSpike += Time.deltaTime;
        //Debug.Log(timer);

        if(spawnTimeFruit >= fruitCooldown)
        {
            spawnTimeFruit = 0;
            spawnFruit();
            Debug.Log("Ha spawneado una fruta");
        }

    }

    public float getScore()
    {
        return score;
    }

    void spawnFruit()
    {
        float spawnPosition = Random.Range(0f,1f);
        // transform.position = mainCamera.ViewportToWorldPoint(new Vector3(spawnPosition, 1, mainCamera.nearClipPlane));
        Debug.Log("posicion del game object: " + transform.position);
        Debug.Log("posicion de la camara: " + mainCamera.ViewportToWorldPoint(new Vector3(spawnPosition, 1, mainCamera.nearClipPlane)));
        Instantiate(fruit, mainCamera.ViewportToWorldPoint(new Vector3(spawnPosition, 1, mainCamera.nearClipPlane)), Quaternion.identity);
    }
}
