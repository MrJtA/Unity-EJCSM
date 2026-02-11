using UnityEngine;
using TMPro;

public class Cronometro : MonoBehaviour
{
    public TextMeshProUGUI textoCronometro;
    private float tiempoTranscurrido;
    private bool detenido = false;

    void Update()
    {
        if (!detenido)
        {
            // Suma del tiempo transcurrido en cada frame
            tiempoTranscurrido += Time.deltaTime;
            int minutos = Mathf.FloorToInt(tiempoTranscurrido / 60);
            int segundos = Mathf.FloorToInt(tiempoTranscurrido % 60);
            textoCronometro.text = "Tiempo: " + string.Format("{0:00}:{1:00}", minutos, segundos);
        }
    }

    public void DetenerCronometro()
    {
        detenido = true;
    }

    public string ObtenerTiempoFormateado()
    {
        return textoCronometro.text;
    }

}