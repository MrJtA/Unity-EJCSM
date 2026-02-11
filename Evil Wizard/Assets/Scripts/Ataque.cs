using UnityEngine;

public class Ataque : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D otro)
    {
        if (otro.CompareTag("Enemigo"))
        {
            Destroy(gameObject);
            otro.GetComponent<Esqueleto>().Morir();
        }
    }
    
}