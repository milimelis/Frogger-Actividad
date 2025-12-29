using UnityEngine;

public class FinalSlot : MonoBehaviour
{
    public bool ocupada = false;               // Para saber si ya está usada
    public Sprite spriteOcupado;               // Sprite que aparecerá al llenarse


    private SpriteRenderer sr;

    private void Start()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Verificamos que quien ha entrado es el jugador
        if (collision.CompareTag("Rana"))
        {
            if (!ocupada)
            {
                // 1. Marcamos la casilla como ocupada
                ocupada = true;
                if (spriteOcupado != null)
                    sr.sprite = spriteOcupado;

            }
            else
            {
                // Opcional: si ya estaba ocupada, lo expulsas o no haces nada
                // collision.transform.position = puntoInicioJugador.position;
            }
        }
    }
}
