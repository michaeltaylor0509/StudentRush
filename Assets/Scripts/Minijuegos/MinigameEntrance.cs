using UnityEngine;
using UnityEngine.SceneManagement;

// Va en un objeto con BoxCollider (Is Trigger) en la escena principal.
// Avanza hacia el jugador como el resto del mundo y, al chocar, carga el minijuego.
public class MinigameEntrance : MonoBehaviour
{
    public string sceneName = "MetroScene"; // nombre EXACTO de la escena del minijuego
    public bool moveWithWorld = true;       // avanza hacia el jugador con la velocidad del mundo

    // static = no se borra al cambiar de escena.
    // La pone a true la salida del minijuego, para que la puerta no vuelva a salir al instante.
    public static bool returningFromMinigame = false;

    bool used = false; // para que solo se dispare una vez

    void Awake()
    {
        // si venimos de vuelta del minijuego, esta puerta se apaga esta vez
        if (returningFromMinigame)
        {
            returningFromMinigame = false;
            gameObject.SetActive(false);
        }
    }

    void Update()
    {
        if (!moveWithWorld) return;

        GameManager gm = GameManager.Instance;
        if (gm == null) return;

        // el mundo va hacia -Z; GetSpeed() es 0 en el menu, pausa o game over
        float dt = Mathf.Min(Time.deltaTime, 0.04f); // mismo limite que el spawner
        transform.Translate(0f, 0f, -gm.GetSpeed() * dt, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        if (used) return;

        // solo reacciona al jugador (busca PlayerController en el objeto o sus padres)
        if (other.GetComponentInParent<PlayerController>() == null) return;

        used = true;
        SceneManager.LoadScene(sceneName);
    }
}