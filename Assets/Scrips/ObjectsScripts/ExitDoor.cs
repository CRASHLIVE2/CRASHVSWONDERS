using UnityEngine;

public class ExitDoor : MonoBehaviour
{
        private void OnTriggerEnter2D(Collider2D collision)
    {
        // Detecta si el que entra tiene el componente LupinBasics
        if (collision.TryGetComponent<LupinBasics>(out var player))
        {
            // Activa el bool del jugador
            player.OnExitDoor = true;
            Debug.Log("Jugador entró al área");
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Detecta si el que sale tiene el componente LupinBasics
        if (collision.TryGetComponent<LupinBasics>(out var player))
        {
            // Desactiva el bool del jugador
            player.OnExitDoor = false;
            Debug.Log("Jugador salió del área");
        }
    }
}
