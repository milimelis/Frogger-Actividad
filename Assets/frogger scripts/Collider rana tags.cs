using UnityEngine;

public class ColliderRanaTags : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //Coches
        if (collision.CompareTag("Coche"))
        {
            Debug.Log("muere");
            transform.position = new Vector3(0f, -4f, 0f);
        }

        //Tronco
        if (collision.CompareTag("Tronco"))
        {
            transform.SetParent(collision.transform);
        }

        //Agua
        if (collision.CompareTag("Agua"))
        {
            Debug.Log("muere");
        }

        if (collision.CompareTag("Meta"))
        {
            Debug.Log("Ganaste");
            
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        // Dejar el tronco al salir
        if (collision.CompareTag("Tronco"))
        {
            transform.SetParent(null);
        }
    }
}
