using UnityEngine;

using UnityEngine.InputSystem;

using System.Collections;





public class MovimientoRana : MonoBehaviour


{
    //Teletransporte lateral
    public float telepLimiteXpos;
    public float telepLimiteXneg;

    //Límite escena vertical
    public float maxY;
    public float minY;

    void Start()

    {

    }


    void Update()

    {
        //Movimiento jugador
        Vector3 direccion = new Vector3(0, 0, 0);

        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            direccion.y = 1;
        }

        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            direccion.y = -1;
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            direccion.x = -1;
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            direccion.x = 1;
        }

        //Teletransporte lateral jugador

        if (transform.position.x > telepLimiteXpos)
        {
            transform.position = new Vector3(-telepLimiteXpos, transform.position.y, 0);
        }
        if (transform.position.x < telepLimiteXneg)
        {
            transform.position = new Vector3(-telepLimiteXneg, transform.position.y, 0);
        }



        //Movimiento suavizado al moverse horizontalmente
        //Declaramos un Coroutine en el eje lateral (x) 

        // Llamada al movimiento
        if (direccion != Vector3.zero)
        {
            StartCoroutine(MoverSuavizado(direccion));
        }

    }

// --- Movimiento suavizado en ambos ejes ---
private IEnumerator MoverSuavizado(Vector2 direccion)
    {
        Vector3 inicio = transform.position;
        Vector3 destino = inicio + new Vector3(direccion.x, direccion.y, 0);

        float duracion = 0.1f;  // tiempo del movimiento
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.deltaTime;
            float t = Mathf.Clamp01(tiempo / duracion);

            transform.position = Vector3.Lerp(inicio, destino, t);

            yield return null;
        }

        transform.position = destino;

        // Aplicar límites verticales
        float yLimit = Mathf.Clamp(transform.position.y, minY, maxY);
        transform.position = new Vector3(transform.position.x, yLimit, 0);
    }



}









