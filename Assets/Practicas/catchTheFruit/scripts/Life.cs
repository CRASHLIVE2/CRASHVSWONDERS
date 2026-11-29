using TMPro;
using UnityEngine;

public class Life : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float lifes = 3;
    public TextMeshProUGUI vidas;
    void Start()
    {
        vidas = GetComponent<TextMeshProUGUI>();
        vidas.text = "Vidas: " + lifes;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void restarVida(float getLifes)
    {
        lifes-= getLifes;
        vidas.text = "Vidas: " + lifes;
        Debug.Log("Vidas restantes: " + lifes);
    }

    public float getLives()
    {
        return lifes;
    }
}
