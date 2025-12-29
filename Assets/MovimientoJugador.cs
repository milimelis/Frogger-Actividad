using UnityEngine;
using UnityEngine.InputSystem;

public class MovimientoJugador : MonoBehaviour
{
    public Rigidbody2D rb;
    public float force;
    public float rotation;
    public float limiteYpos;
    public float limiteYneg;
    public float limiteXpos;
    public float limiteXneg;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.aKey.isPressed)
        {
            transform.localEulerAngles = transform.localEulerAngles + new Vector3(0, 0, 1) * rotation * Time.deltaTime;

        }
        if (Keyboard.current.dKey.isPressed)
        {
            transform.localEulerAngles = transform.localEulerAngles + new Vector3(0, 0, -1) * rotation * Time.deltaTime;

        }
        if (Keyboard.current.wKey.isPressed)
        {
            rb.AddForce(transform.up * force * Time.deltaTime);
        }
       
    
        if (transform.position.y > limiteYpos)
        {
            transform.position = new Vector3(transform.position.x, -limiteYpos, 0);
        }
        if (transform.position.y < limiteYneg)
        {
            transform.position = new Vector3(transform.position.x, -limiteYneg, 0);
        }
        if (transform.position.x > limiteXpos)
        {
            transform.position = new Vector3(-limiteXpos, transform.position.y, 0);
        }
        if (transform.position.x < limiteXneg)
        {
            transform.position = new Vector3(-limiteXneg, transform.position.y, 0);
        }
    }

}