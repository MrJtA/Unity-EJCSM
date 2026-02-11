using UnityEngine;
using System.Collections;

public class Musica : MonoBehaviour
{
    private AudioSource fuenteAudio;
    public AudioClip musicaGameOver;

    void Awake()
    {
        fuenteAudio = GetComponent<AudioSource>();
    }

    public void DetenerYMusicaMuerte()
    {
        StartCoroutine(Muerte());
    }

    IEnumerator Muerte()
    {
        fuenteAudio.Stop(); 
        // Delay de 2.5 segundos
        yield return new WaitForSeconds(2.5f); 
        fuenteAudio.clip = musicaGameOver;
        fuenteAudio.loop = false;
        fuenteAudio.Play();
    }
    
}