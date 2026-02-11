using UnityEngine;

public class Esqueleto : MonoBehaviour
{
    public float velocidad = 4f;
    private float direccionX = -1f;

    void Update()
    {
        // Mueve al enemigo hacia la izquierda constantemente
        transform.Translate(Vector2.right * direccionX * velocidad * Time.deltaTime);
    }

    public void ConfigurarDireccion(float nuevaDir)
    {
        direccionX = nuevaDir;

        // Girar el sprite: si va a la derecha (1), la escala es normal. 
        // Si va a la izquierda (-1), invertimos la escala en X.
        if (direccionX < 0) {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        } else {
            transform.localScale = new Vector3(-Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
    }

    public void Morir() 
    {
        velocidad = 0;
        this.enabled = false; 
        GetComponent<Collider2D>().enabled = false;
        if (GetComponent<Rigidbody2D>() != null)
        {
            GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;
        }
        GetComponent<Animator>().SetTrigger("morir");
        Destroy(gameObject, 1f);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Hacer daño al mago que lo haya tocado
        if (collision.CompareTag("Player"))
        {
            Mago mago = collision.GetComponent<Mago>();
            if (mago != null)
            {
                mago.RecibirDaño();
            }
        }
    }

}