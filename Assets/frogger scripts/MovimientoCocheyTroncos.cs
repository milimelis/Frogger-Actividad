using UnityEngine;

public class MovimientoCocheyTroncos : MonoBehaviour
{
    public float velocidad = 3f;
    public bool vaHaciaDerecha = true;

    //Teletransporte lateral
    public float telepLimiteXpos;
    public float telepLimiteXneg;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float direccion = vaHaciaDerecha ? 1f : -1f;
        transform.Translate(Vector3.right * direccion * velocidad * Time.deltaTime);

        //Teletransporte lateral jugador

        if (transform.position.x > telepLimiteXpos)
        {
            transform.position = new Vector3(-telepLimiteXpos, transform.position.y, 0);
        }
        if (transform.position.x < telepLimiteXneg)
        {
            transform.position = new Vector3(-telepLimiteXneg, transform.position.y, 0);
        }
             
    }
    
}
