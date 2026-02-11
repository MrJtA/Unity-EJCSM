using UnityEngine;

public class SpawnerFantasmas : MonoBehaviour
{
    public GameObject enemigoPrefab; // Aquí arrastraremos el Prefab azul
    public float tiempoEntreSpawn = 1f;
    public float rangoX = 15f; // Qué tan lejos a la izquierda/derecha pueden salir
    public float alturaY = -1.74f; // A qué altura quieres que aparezcan

    void Start()
    {
        // Esto llama a la función "Spawn" repetidamente
        InvokeRepeating("SpawnEnemigo", 1f, tiempoEntreSpawn);
    }

    void SpawnEnemigo()
    {
        // 1. En lugar de elegir solo los bordes, elegimos un punto CUALQUIERA entre -rangoX y rangoX
        float posX = Random.Range(-rangoX, rangoX); 
        
        Vector3 posicionSpawn = new Vector3(posX, alturaY, 0);

        // 2. Creamos el enemigo
        GameObject nuevoEnemigo = Instantiate(enemigoPrefab, posicionSpawn, Quaternion.identity);
        
        // 3. Para la dirección, si quieres que caminen según dónde aparecieron:
        // Si aparece a la izquierda del centro (negativo), que camine a la derecha.
        // Si aparece a la derecha del centro (positivo), que camine a la izquierda.
        int direccion = (posX < 0) ? 1 : -1;

        nuevoEnemigo.GetComponent<Fantasma>().ConfigurarDireccion(direccion);
    }
    
}