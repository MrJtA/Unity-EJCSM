using UnityEngine;

public class SpawnerMagos : MonoBehaviour
{
    public GameObject enemigoPrefab; 
    public float tiempoEntreSpawn = 3f;
    public float rangoX = 15f; 
    public float alturaMinY = 1f;
    public float alturaMaxY = 5.5f;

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
        // 1. Posición horizontal aleatoria
        float posX = Random.Range(-rangoX, rangoX); 
        // 2. Altura aleatoria dentro del rango del cielo
        float posY = Random.Range(alturaMinY, alturaMaxY);
        Vector3 posicionSpawn = new Vector3(posX, posY, 0);
        // 3. Crear el Fantasma
        GameObject nuevoEnemigo = Instantiate(enemigoPrefab, posicionSpawn, Quaternion.identity); 
        // Puede salir mirando a la izquierda o derecha
        int direccion = (posX < 0) ? 1 : -1;
        nuevoEnemigo.GetComponent<Fantasma>().ConfigurarDireccion(direccion);
    }

}