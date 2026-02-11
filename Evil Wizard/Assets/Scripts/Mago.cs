using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections;
using TMPro;

public class Mago : MonoBehaviour
{
    public float velocidadHorizotal = 10f;
    public float velocidadVertical = 10f;
    public int vidas = 3;
    public AudioSource altavoz;
    public AudioClip sonidoSalto;
    public AudioClip sonidoAtaque1;
    public AudioClip sonidoAtaque2;
    public AudioClip sonidoGolpe;
    public AudioClip sonidoMuerte;
    public GameObject objetoGameOver;
    public Corazones scriptVidas;
    public LayerMask Enemigos;
    public Transform puntoDeAtaque;
    public float radioAtaque = 3f;
    public float tiempoInvencibilidad = 1.5f;
    public TextMeshProUGUI tiempoFinal;
    public int puntos = 0;
    public TextMeshProUGUI puntosFinales;
    private bool esInvencible = false;
    private bool muerto = false;
    private Rigidbody2D rb;
    private Animator animacion;
    private float movimientoHorizontal;
    private bool enSuelo;
    private Vector3 escalaOriginal;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animacion = GetComponent<Animator>();
        escalaOriginal = transform.localScale;
        rb.freezeRotation = true;
    }

    void Update()
    {
        if (Keyboard.current == null || muerto)
        {
            return;
        }

        // Movimiento horizontal
        if (Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed)
            movimientoHorizontal = -1;
        else if (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed)
            movimientoHorizontal = 1;
        else
            movimientoHorizontal = 0;

        // Salto
        if (Keyboard.current.spaceKey.wasPressedThisFrame && enSuelo)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, velocidadVertical);
            altavoz.PlayOneShot(sonidoSalto);
        }

        // Ataques
        if (Mouse.current != null)
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                animacion.SetTrigger("ataque1");
                altavoz.PlayOneShot(sonidoAtaque1);
                StartCoroutine(EsperarYAtacar());
            }
            if (Mouse.current.rightButton.wasPressedThisFrame)
            {
                animacion.SetTrigger("ataque2");
                altavoz.PlayOneShot(sonidoAtaque2);
                StartCoroutine(EsperarYAtacar());
            }
        }

        // Animaciones
        animacion.SetFloat("velocidadHorizontal", Mathf.Abs(movimientoHorizontal));
        animacion.SetBool("estaSaltando", !enSuelo);
        animacion.SetFloat("velocidadVertical", rb.linearVelocity.y);
        if (movimientoHorizontal > 0)
            transform.localScale = escalaOriginal;
        else if (movimientoHorizontal < 0)
            transform.localScale = new Vector3(-escalaOriginal.x, escalaOriginal.y, escalaOriginal.z);
    
    }

    void FixedUpdate()
    {
        if (muerto || rb.bodyType == RigidbodyType2D.Static) 
        {
            return; 
        }
        rb.linearVelocity = new Vector2(movimientoHorizontal * velocidadHorizotal, rb.linearVelocity.y);
    }

    public void Atacar() {
        if (puntoDeAtaque == null)
        {
            return;
        }
        Collider2D[] enemigos = Physics2D.OverlapCircleAll(puntoDeAtaque.position, radioAtaque, Enemigos);
        foreach(Collider2D enemigo in enemigos)
        {
            if (enemigo.GetComponent<Esqueleto>() != null)
            {
                enemigo.GetComponent<Esqueleto>().Morir();
                puntos++;
            }
            if (enemigo.GetComponent<Fantasma>() != null)
            {
                enemigo.GetComponent<Fantasma>().Morir();
                puntos++;
            }
        }
    }

    IEnumerator EsperarYAtacar()
    {
        yield return new WaitForSeconds(0.3f);
        Atacar();
    }


    public int ObtenerPuntos()
    {
        return puntos;
    }

    public void RecibirDaño()
    {
        if (muerto || esInvencible)
        {
            return;
        }
        vidas--;
        scriptVidas.ActualizarCorazones(vidas);
        if (vidas > 0)
        {
            animacion.SetTrigger("golpe");
            altavoz.PlayOneShot(sonidoGolpe);
            StartCoroutine(ActivarCooldown());
        }
        else
        {
            Morir();
        }
    }

    void Morir()
    {
        muerto = true;
        Cronometro cronometro = Object.FindFirstObjectByType<Cronometro>();
        if (cronometro != null)
        {
            cronometro.DetenerCronometro();
        }
        animacion.ResetTrigger("golpe");
        animacion.SetTrigger("morir");
        // Caída al suelo del cadáver
        rb.bodyType = RigidbodyType2D.Dynamic; 
        rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        rb.constraints = RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        Invoke("ActivarPantallaGameOver", 2f);
        StartCoroutine(RetrasarSonidoMuerte());
        Musica musica = Object.FindFirstObjectByType<Musica>();
        if (musica != null)
        {
            musica.DetenerYMusicaMuerte();
        }
    }

    IEnumerator RetrasarSonidoMuerte() 
    { 
        yield return new WaitForSeconds(0.6f);
        altavoz.PlayOneShot(sonidoMuerte); 
    }

    void ActivarPantallaGameOver() 
    {
        if (objetoGameOver != null) 
        {
            objetoGameOver.SetActive(true);
            Cronometro cronometro = Object.FindFirstObjectByType<Cronometro>();
            Puntos puntos = Object.FindFirstObjectByType<Puntos>();
            if (cronometro != null && tiempoFinal != null)
            {
                tiempoFinal.text = cronometro.ObtenerTiempoFormateado();
            }
            if (puntosFinales != null)
            {
                puntosFinales.text = puntos.ObtenerPuntosFormateado();
            }
        }
    }

    IEnumerator ActivarCooldown()
    {
        esInvencible = true;
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        float tiempoPasado = 0;
        while (tiempoPasado < tiempoInvencibilidad)
        {
            // Se produce un efecto parpadeante transparente en el sprite del personaje
            sr.color = new Color(1, 1, 1, 0.4f);
            yield return new WaitForSeconds(0.1f);
            sr.color = new Color(1, 1, 1, 1f);
            yield return new WaitForSeconds(0.1f);
            tiempoPasado += 0.2f;
        }
        sr.color = new Color(1, 1, 1, 1f);
        esInvencible = false;
    }

    private void OnCollisionEnter2D(Collision2D collision) 
    {
        enSuelo = true;
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        enSuelo = false;
    }

    // Vista del rango de ataque
    private void OnDrawGizmosSelected()
    {
        if (puntoDeAtaque != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(puntoDeAtaque.position, radioAtaque);
        }
    }
    
}