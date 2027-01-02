using TMPro;           // para los textos TextMeshPro
using UnityEngine;
using UnityEngine.UI;  // para la barra (Image)

// Pinta en pantalla los datos del GameManager y enseña los paneles.
public class UIManager : MonoBehaviour {
    public GameObject[] hudElements;  // lo que se oculta en el menú (mete aquí también la barra)

    public TMP_Text timeText;        // el tiempo en número
    public TMP_Text scoreText;       // puntos
    public TMP_Text distanceText;    // metros recorridos
    public TMP_Text coinsText;       // monedas

    [Header("Barra de puntualidad")]
    public Image timeBar;                  // el relleno (Image Type = Filled)
    public RectTransform clockIcon;        // el reloj de la punta (hijo de la barra de fondo)
    public float barPadding = 4f;          // el margen que le diste al relleno dentro del fondo
    public float smoothSpeed = 8f;         // lo rápido que se desliza la barra (más alto = más rápido)
    public bool pulseInDanger = true;      // el reloj late cuando queda poco
    public bool showTimeNumber = true;     // false = solo se ve la barra, sin número
    [Range(0f, 1f)] public float warningAt = 0.4f; // si queda menos de esto, amarilla
    [Range(0f, 1f)] public float dangerAt = 0.2f;  // si queda menos de esto, roja
    public Color okColor = new Color(0.25f, 0.8f, 0.35f);
    public Color warningColor = new Color(1f, 0.8f, 0.1f);
    public Color dangerColor = new Color(0.9f, 0.2f, 0.2f);

    [Header("Aviso al ganar o perder tiempo")]
    public TMP_Text timeChangeText;        // el "+5 s" / "-5 s" (hijo del reloj, opcional)
    public float textOffsetY = -45f;       // dónde sale el texto respecto al reloj
    public float feedbackDuration = 1f;    // lo que dura el aviso
    public Color gainColor = new Color(1f, 0.85f, 0.2f); // dorado: gano tiempo
    public Color lossColor = new Color(1f, 0.3f, 0.3f);  // rojo: pierdo tiempo

    [Header("Paneles")]
    public GameObject startPanel;     // menú de inicio con los controles
    public GameObject pausePanel;     // menú de pausa
    public GameObject gameOverPanel;  // pantalla de derrota
    public TMP_Text finalScoreText;   // puntos finales dentro del game over

    GameManager gm; // atajo para no escribir GameManager.Instance siempre

    float shownProgress;    // lo que enseña la barra ahora (va detrás del valor real)
    float feedbackTimer;    // cuenta atrás del aviso
    Color feedbackColor;    // color del aviso
    Image clockImage;       // la imagen del reloj, para ponerle color
    int lastSeconds = -1;   // para cambiar el texto del tiempo solo cuando cambia el segundo
    int lastCoins = -1;     // lo mismo con las monedas
    float textTimer;        // puntos y metros cambian siempre, así que los pinto 10 veces por segundo

    void Start() {
        gm = GameManager.Instance;
        gm.onTimeChanged += ShowTimeChange; // me avisa cuando el tiempo sube o baja de golpe

        // el reloj siempre anclado a la izquierda y centrado, así solo muevo su X
        if (clockIcon != null) {
            clockIcon.anchorMin = new Vector2(0f, 0.5f);
            clockIcon.anchorMax = new Vector2(0f, 0.5f);
            clockIcon.pivot = new Vector2(0.5f, 0.5f);
            clockImage = clockIcon.GetComponent<Image>();
        }

        if (timeChangeText != null) timeChangeText.gameObject.SetActive(false);
        shownProgress = 1f - gm.GetTimeNormalized(); // empiezo ya en su sitio, sin deslizar
    }

    void OnDestroy() {
        if (gm != null) gm.onTimeChanged -= ShowTimeChange;
    }

    void Update() {
        // el HUD solo se ve cuando ya hemos empezado; el panel de inicio, al revés
        foreach (GameObject element in hudElements) element.SetActive(gm.isStarted);
        startPanel.SetActive(!gm.isStarted);
        if (timeText != null) timeText.gameObject.SetActive(gm.isStarted && showTimeNumber);

        UpdateTexts();
        UpdateBar();
        UpdateFeedback();

        // paneles: solo se ve el que toca
        pausePanel.SetActive(gm.isPaused);
        gameOverPanel.SetActive(gm.isGameOver);
        if (gm.isGameOver) finalScoreText.text = "Puntos: " + gm.GetScore().ToString("N0");
    }

    void UpdateTexts() {
        // tiempo en minutos:segundos, solo si ha cambiado el segundo
        int totalSeconds = Mathf.CeilToInt(gm.remainingTime);
        if (totalSeconds != lastSeconds) {
            lastSeconds = totalSeconds;
            int minutes = totalSeconds / 60;
            int seconds = totalSeconds % 60; // % = resto de la división
            if (timeText != null) timeText.text = minutes + ":" + seconds.ToString("00"); // "00" = siempre dos cifras
        }

        // monedas, solo si han cambiado
        if (gm.coins != lastCoins) {
            lastCoins = gm.coins;
            coinsText.text = "Monedas: " + gm.coins;
        }

        // puntos y metros, 10 veces por segundo (unscaledDeltaTime = tiempo real, cuenta aunque haya pausa)
        textTimer -= Time.unscaledDeltaTime;
        if (textTimer <= 0f) {
            textTimer = 0.1f;
            scoreText.text = "Puntos: " + gm.GetScore().ToString("N0"); // "N0" = con miles y sin decimales
            distanceText.text = (int)gm.distance + " m";
        }
    }

    void UpdateBar() {
        // lo que ha avanzado el tiempo: 0 = salgo de casa, 1 = llego tarde
        float target = 1f - gm.GetTimeNormalized();

        // la barra va hacia el valor real poco a poco (igual que la cámara con Lerp)
        shownProgress = Mathf.Lerp(shownProgress, target, Mathf.Clamp01(smoothSpeed * Time.unscaledDeltaTime));

        // el relleno se llena y cambia de color según lo que queda
        float timeLeft = 1f - shownProgress;
        if (timeBar != null) {
            timeBar.fillAmount = shownProgress;
            if (timeLeft <= dangerAt) timeBar.color = dangerColor;
            else if (timeLeft <= warningAt) timeBar.color = warningColor;
            else timeBar.color = okColor;
        }

        // el reloj va en la punta del relleno
        if (clockIcon != null) {
            RectTransform bar = clockIcon.parent as RectTransform; // el fondo de la barra
            float startX = barPadding;
            float endX = bar.rect.width - barPadding;
            clockIcon.anchoredPosition = new Vector2(Mathf.Lerp(startX, endX, shownProgress), 0f);

            // tamaño del reloj: late si queda poco y crece un poco con el aviso
            float scale = 1f;
            if (pulseInDanger && timeLeft <= dangerAt && !gm.isGameOver) scale += 0.15f * Mathf.Sin(Time.unscaledTime * 8f);
            if (feedbackTimer > 0f) scale += 0.35f * (feedbackTimer / feedbackDuration);
            clockIcon.localScale = Vector3.one * scale;
        }
    }

    // me llama el GameManager cuando el tiempo cambia de golpe (change > 0 gano, < 0 pierdo)
    void ShowTimeChange(float change) {
        feedbackTimer = feedbackDuration;
        feedbackColor = change > 0f ? gainColor : lossColor;

        if (timeChangeText != null) {
            string sign = change > 0f ? "+" : "-";
            timeChangeText.text = sign + Mathf.RoundToInt(Mathf.Abs(change)) + " s";
            timeChangeText.gameObject.SetActive(true);
        }
    }

    // el reloj se tiñe del color del aviso y vuelve a blanco, y el texto sube y se desvanece
    void UpdateFeedback() {
        if (feedbackTimer <= 0f) return;

        feedbackTimer -= Time.unscaledDeltaTime;
        float k = Mathf.Clamp01(feedbackTimer / feedbackDuration); // 1 al empezar, 0 al acabar

        if (clockImage != null) clockImage.color = Color.Lerp(Color.white, feedbackColor, k);

        if (timeChangeText != null) {
            Color c = feedbackColor;
            c.a = k; // se va quedando transparente
            timeChangeText.color = c;
            timeChangeText.rectTransform.anchoredPosition = new Vector2(0f, textOffsetY - 25f * (1f - k));
            if (feedbackTimer <= 0f) timeChangeText.gameObject.SetActive(false);
        }
    }

    // las llaman los botones desde el Inspector (evento On Click)
    public void OnPlay() { gm.StartGame(); }
    public void OnResume() { gm.Resume(); }
    public void OnRestart() { gm.Restart(); }
}
