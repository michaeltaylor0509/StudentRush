using UnityEngine;
using UnityEngine.SceneManagement;

// Va en un objeto con BoxCollider (Is Trigger) al final del minijuego.
// Vuelve a la escena principal al chocar o si el jugador se cae del mapa.
public class MinigameExit : MonoBehaviour
{
    public string returnScene = "Prototype"; // escena a la que volvemos
    public float fallY = -5f;                // por debajo de esta altura, volvemos

    Transform player;
    bool leaving = false;

    void Start()
    {
        // buscamos al jugador del metro
        MetroPlayerController p = FindAnyObjectByType<MetroPlayerController>();
        if (p != null) player = p.transform;
    }

    void Update()
    {
        // red de seguridad: si se cae del mapa, volvemos igualmente
        if (!leaving && player != null && player.position.y < fallY)
            Leave();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<MetroPlayerController>() != null)
            Leave();
    }

    void Leave()
    {
        if (leaving) return;
        leaving = true;

        GameManager.skipMenu = true;                     // Prototype empieza sin menu
        MinigameEntrance.returningFromMinigame = true;   // y la puerta no sale otra vez
        SceneManager.LoadScene(returnScene);
    }
}