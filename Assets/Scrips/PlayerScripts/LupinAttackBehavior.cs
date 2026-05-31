using UnityEngine;
using UnityEngine.Tilemaps;

public class LupinAttackBehavior : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ejemplo: detectar enemigos por tag
        if (collision.CompareTag("Untagged"))
        {
            Debug.Log("Golpe al enemigo: " + collision.name);
            // Aquí puedes llamar daño, efectos, etc.
        }
        else
        {
            Debug.Log("Golpeaste algo");
        }

        /*
        Tilemap tm = collision.GetComponent<Tilemap>();
        if (tm == null) return; // no es un tilemap

        // 1) Punto de contacto sobre el collider (Composite o Tilemap)
        Vector2 contact = collision.ClosestPoint(transform.position);

        // 2) Empuje minusculo hacia el interior del tile
        Vector2 dir = (Vector2)transform.position - contact;
        contact -= dir.normalized * (0.01f * tm.cellSize.x);

        // 3) Convertir a celda y destruir
        Vector3Int cell = tm.WorldToCell(contact);

        Debug.DrawLine(transform.position, contact, Color.cyan, 0.5f);

        if (tm.HasTile(cell))
        {
            tm.SetTile(cell, null);
            // partículas / sonido aquí
        }
        */
    }
}
