using TMPro;           // para los textos TextMeshPro
using UnityEngine;
using UnityEngine.UI;  // para la barra (Image)

// Pinta en pantalla los datos del GameManager y enseña los paneles.
// Solo cambia un texto o panel cuando su valor cambia (en WebGL escribir textos cada frame pesa).
public class UIManager : MonoBehaviour
{
    public GameObject[] hudElements;  // los elementos del HUD (se ocultan en el menú). Mete aquí también la barra

    public TMP_Text timeText;        // tiempo que queda (número)
    public TMP_Text scoreText;       // puntos
    public TMP_Text distanceText;    // metros recorridos
    public TMP_Text coinsText;       // monedas

    [Header("Barra de puntualidad")]
    public Image timeBar;                  // la imagen de relleno (Image Type = Filled)
    public bool showTimeNumber = true;     // si es false, solo se ve la barra (sin número)
    [Range(0f, 1f)] public float warningAt = 0.4f; // por debajo de esto la barra se pone amarilla
    [Range(0f, 1f)] public float dangerAt = 0.2f;  // por debajo de esto, roja
    public Color okColor = new Color(0.25f, 0.8f, 0.35f);
    public Color warningColor = new Color(1f, 0.8f, 0.1f);
    public Color dangerColor = new Color(0.9f, 0.2f, 0.2f);

    [Header("Paneles")]
    public GameObject startPanel;     // menú de inicio con los controles
    public GameObject pausePanel;     // menú de pausa
    public GameObject gameOverPanel;  // pantalla de derrota
    public TMP_Text finalScoreText;   // puntos finales dentro del game over

    GameManager gm; // atajo para no escribir GameManager.Instance siempre

    // lo último que pinté, para repintar solo si cambia
    bool firstFrame = true;
    bool lastStarted, lastPaused, lastGameOver, lastShowNumber;
    int lastSeconds = -1;
    int lastCoins = -1;
    float lastFill = -1f;
    float textTimer; // cada cuánto repinto puntos y metros (cambian cada frame)

    void Start()
    {
        gm = GameManager.Instance;
    }

    void Update()
    {
        if (gm == null) return;

        // HUD y menú de inicio: solo cuando cambia el estado
        if (firstFrame || gm.isStarted != lastStarted || showTimeNumber != lastShowNumber)
        {
            lastStarted = gm.isStarted;
            lastShowNumber = showTimeNumber;

            foreach (GameObject element in hudElements)
                if (element != null) element.SetActive(lastStarted);

            if (startPanel != null) startPanel.SetActive(!lastStarted);
            // el número del tiempo se enseña si hemos empezado y la opción está activa
            if (timeText != null) timeText.gameObject.SetActive(lastStarted && showTimeNumber);
        }

        // tiempo: minutos:segundos, solo cuando cambia el segundo
        int totalSeconds = Mathf.CeilToInt(gm.remainingTime);
        if (firstFrame || totalSeconds != lastSeconds)
        {
            lastSeconds = totalSeconds;
            if (timeText != null)
            {
                int minutes = totalSeconds / 60;
                int seconds = totalSeconds % 60; // % = resto de la división
                timeText.text = minutes + ":" + seconds.ToString("00"); // "00" = siempre dos cifras
            }
        }

        // barra de puntualidad: se rellena según el tiempo que queda y cambia de color
        if (timeBar != null)
        {
            float fill = gm.GetTimeNormalized();
            if (firstFrame || !Mathf.Approximately(fill, lastFill))
            {
                lastFill = fill;
                timeBar.fillAmount = fill;
                if (fill <= dangerAt) timeBar.color = dangerColor;
                else if (fill <= warningAt) timeBar.color = warningColor;
                else timeBar.color = okColor;
            }
        }

        // puntos y metros cambian cada frame: los repinto 10 veces por segundo
        // (unscaledDeltaTime = tiempo real, sigue contando aunque el juego esté en pausa)
        textTimer -= Time.unscaledDeltaTime;
        if (firstFrame || textTimer <= 0f)
        {
            textTimer = 0.1f;
            if (scoreText != null) scoreText.text = "Puntos: " + gm.GetScore().ToString("N0"); // "N0" = con miles y sin decimales
            if (distanceText != null) distanceText.text = (int)gm.distance + " m";
        }

        // monedas: solo cuando cambian
        if (firstFrame || gm.coins != lastCoins)
        {
            lastCoins = gm.coins;
            if (coinsText != null) coinsText.text = "Monedas: " + gm.coins;
        }

        // paneles: solo se ve el que toca
        if (firstFrame || gm.isPaused != lastPaused)
        {
            lastPaused = gm.isPaused;
            if (pausePanel != null) pausePanel.SetActive(lastPaused);
        }

        if (firstFrame || gm.isGameOver != lastGameOver)
        {
            lastGameOver = gm.isGameOver;
            if (gameOverPanel != null) gameOverPanel.SetActive(lastGameOver);
            if (lastGameOver && finalScoreText != null)
                finalScoreText.text = "Puntos: " + gm.GetScore().ToString("N0");
        }

        firstFrame = false;
    }

    // las llaman los botones desde el Inspector (evento On Click)
    public void OnPlay()    { gm.StartGame(); }
    public void OnResume()  { gm.Resume(); }
    public void OnRestart() { gm.Restart(); }
}
