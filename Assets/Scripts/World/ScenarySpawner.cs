using System.Collections.Generic;
using UnityEngine;

// Pone las calles por delante del jugador y las reutiliza cuando se quedan atrás.
// El archivo se llama ScenarySpawner pero la clase es ScenerySpawner, no cambies ninguno de los dos.
public class ScenerySpawner : MonoBehaviour {
    [Header("Calles normales (los 3 arrays con el mismo tamaño)")]
    public GameObject[] streetPrefabs;   // calles que salen al azar
    public int[] weights;                // probabilidad de cada una
    public int[] maxInARow;              // máximo de veces seguidas de cada una

    [Header("Calles especiales")]
    public GameObject emptyStreetPrefab; // las primeras calles, vacías
    public int startEmptyTiles = 3;

    [Header("Medidas")]
    public float tileScale = 1f;
    public float streetLength = 30f;     // largo de cada calle, todas igual y con el pivote al inicio
    public float offsetX = 0f;
    public float offsetY = 0f;
    public float viewDistance = 120f;    // hasta dónde pongo calles por delante
    public float startZ = -10f;          // dónde empieza la primera calle
    public float recycleZ = -45f;        // por detrás de esto se reutiliza

    List<GameObject> active = new List<GameObject>(); // calles que se ven (la primera es la más cercana)
    List<GameObject> stored = new List<GameObject>(); // calles apagadas, guardadas para reutilizar

    float nextZ;         // dónde va la siguiente calle
    int placed = 0;      // calles puestas en total
    int lastType = -1;   // última calle normal que salió
    int repeats = 0;     // veces seguidas que ha salido

    void Start() {
        // si los arrays no miden lo mismo avisa y se para, para que no pete
        if (streetPrefabs == null || streetPrefabs.Length == 0) {
            Debug.LogError("ScenerySpawner: streetPrefabs está vacío");
            enabled = false;
            return;
        }
        if (weights.Length != streetPrefabs.Length || maxInARow.Length != streetPrefabs.Length) {
            Debug.LogError("ScenerySpawner: streetPrefabs, weights y maxInARow tienen que medir lo mismo");
            enabled = false;
            return;
        }

        nextZ = startZ;
        Fill();
    }

    void Update() {
        // el mundo solo se mueve si se está jugando (no en menú, pausa ni game over)
        float move = 0f;
        GameManager gm = GameManager.Instance;
        // limito el tiempo de un frame: con pocos FPS el mundo no se salta los obstáculos
        float dt = Mathf.Min(Time.deltaTime, 0.04f);
        if (gm != null && gm.IsPlaying()) move = gm.GetSpeed() * dt;

        // muevo todas las calles hacia el jugador (hacia -Z)
        foreach (GameObject s in active) s.transform.position += Vector3.back * move;
        nextZ -= move;

        // las que se quedan muy atrás las apago y las guardo
        while (active.Count > 0 && active[0].transform.position.z + streetLength < recycleZ) {
            GameObject old = active[0];
            active.RemoveAt(0);
            old.SetActive(false);
            stored.Add(old);
        }

        Fill();
    }

    // pone calles por delante hasta llegar a la distancia de visión
    void Fill() {
        while (nextZ < viewDistance) {
            GameObject prefab = ChoosePrefab();
            GameObject street = GetStreet(prefab);
            street.transform.position = new Vector3(offsetX, offsetY, nextZ);
            active.Add(street);

            nextZ += streetLength;
            placed++;
        }
    }

    // las primeras salen vacías y luego al azar
    GameObject ChoosePrefab() {
        if (placed < startEmptyTiles && emptyStreetPrefab != null) return emptyStreetPrefab;
        return ChooseStreet();
    }

    // ruleta con pesos, sin repetir una calle más veces de las permitidas
    GameObject ChooseStreet() {
        int total = 0;
        for (int i = 0; i < streetPrefabs.Length; i++) {
            if (i == lastType && repeats >= maxInARow[i]) continue; // esta ya se repitió el máximo
            total += weights[i];
        }
        if (total <= 0) return streetPrefabs[0]; // por si acaso

        int roll = Random.Range(0, total);
        for (int i = 0; i < streetPrefabs.Length; i++) {
            if (i == lastType && repeats >= maxInARow[i]) continue;
            if (roll < weights[i]) {
                if (i == lastType) repeats++;
                else {
                    lastType = i;
                    repeats = 1;
                }
                return streetPrefabs[i];
            }
            roll -= weights[i];
        }
        return streetPrefabs[0];
    }

    // busca una calle apagada del mismo tipo, y si no hay crea una nueva
    GameObject GetStreet(GameObject prefab) {
        for (int i = 0; i < stored.Count; i++) {
            if (stored[i].name == prefab.name + "(Clone)") {
                GameObject s = stored[i];
                stored.RemoveAt(i);
                s.SetActive(true);
                return s;
            }
        }
        GameObject n = Instantiate(prefab, transform);
        n.transform.localScale = Vector3.one * tileScale;
        return n;
    }
}
