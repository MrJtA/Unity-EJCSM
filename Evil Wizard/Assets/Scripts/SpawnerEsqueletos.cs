using UnityEngine;

public class SpawnerEsqueletos : MonoBehaviour
{
    public GameObject enemigoPrefab;
    public float tiempoEntreSpawn = 2f;
    public float rangoX = 15f;
    public float alturaY = -1.74f;

    void Start()
    {
        InvokeRepeating("SpawnEnemigo", 1f, tiempoEntreSpawn);
    }

    void SpawnEnemigo()
    {
        Mago scriptMago = Object.FindFirstObjectByType<Mago>();
        if (scriptMago == null || scriptMago.vidas <= 0) 
        {
            CancelInvoke("SpawnEnemigo");
            return;
        }
        // Posición horizontal aleatoria
        float posX = Random.Range(-rangoX, rangoX);
        // Siempre spawnean en la misma linea de altura, encajando con el suelo del escenario
        Vector3 posicionSpawn = new Vector3(posX, alturaY, 0);
        GameObject nuevoEnemigo = Instantiate(enemigoPrefab, posicionSpawn, Quaternion.identity);
        // Puede salir mirando a la izquierda o derecha
        int direccion = (posX < 0) ? 1 : -1;
        nuevoEnemigo.GetComponent<Esqueleto>().ConfigurarDireccion(direccion);
    }
    
}