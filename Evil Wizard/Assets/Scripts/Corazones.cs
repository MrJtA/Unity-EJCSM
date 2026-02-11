using UnityEngine;
using UnityEngine.UI;

public class Corazones : MonoBehaviour
{
    public Image[] corazones;
    public Sprite corazon;

    public void ActualizarCorazones(int vidasActuales)
    {
        for (int i = 0; i < corazones.Length; i++)
        {
            if (i < vidasActuales)
            {
                corazones[i].sprite = corazon;
            }
            else
            {
                corazones[i].color = Color.gray;
            }
        }
    }
    
}