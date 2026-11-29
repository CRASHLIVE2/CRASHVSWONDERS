using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float score;
    public TextMeshProUGUI puntaje;
    void Start()
    {
        puntaje = GetComponent<TextMeshProUGUI>();
        puntaje.text = "Score: " + score;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void sumarPuntaje(float getScore)
    {
        score+= getScore;
        puntaje.text = "Score: " + score;
        Debug.Log("se sumaron puntos:" + score);
    }
}
