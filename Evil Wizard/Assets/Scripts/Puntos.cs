using UnityEngine;
using TMPro;

public class Puntos : MonoBehaviour
{
    public TextMeshProUGUI textoPuntos;
    private Mago mago;

    void Start()
    {
        mago = Object.FindFirstObjectByType<Mago>();
    }

    void Update()
    {
        if (mago != null)
        {
            textoPuntos.text = "Puntos: " + mago.ObtenerPuntos().ToString();
        }
    }

    public string ObtenerPuntosFormateado()
    {
        return textoPuntos.text;
    }

}