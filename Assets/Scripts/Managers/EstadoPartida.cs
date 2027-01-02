using UnityEngine;
using UnityEngine.SceneManagement;

// La "mochila" de la partida. Es static, así que no se borra al cambiar de escena.
// Antes de irme a un minijuego guardo aquí todo, y al volver el GameManager lo recupera.
public static class EstadoPartida {
    public static bool hasRun;           // true = hay una partida guardada esperando a que vuelva

    public static float distance;        // metros recorridos
    public static float playTime;        // segundos jugados
    public static float remainingTime;   // tiempo que me queda para llegar
    public static float maxTime = 60f;   // el máximo de tiempo
    public static int coins;             // monedas de esta partida
    public static double score;          // puntos

    public static string mainScene = "Prototype"; // la escena del juego, a la que se vuelve

    // copia la partida a la mochila (la llama el GameManager antes de cambiar de escena)
    public static void Save(float d, float pt, float rt, float mt, int c, double s) {
        distance = d;
        playTime = pt;
        remainingTime = rt;
        maxTime = mt;
        coins = c;
        score = s;
        hasRun = true;
    }

    // vacía la mochila: partida nueva (reiniciar, jugar desde el menú...)
    public static void Clear() {
        hasRun = false;
        distance = 0f;
        playTime = 0f;
        remainingTime = 0f;
        coins = 0;
        score = 0;
    }

    // la llaman los minijuegos al acabar: sumo o resto segundos (+ gano, - pierdo) y vuelvo al juego
    public static void ReturnFromMinigame(float timeChange) {
        remainingTime = Mathf.Clamp(remainingTime + timeChange, 0f, maxTime);
        SceneManager.LoadScene(mainScene);
    }
}
