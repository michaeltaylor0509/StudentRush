using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class BusMinigame : MonoBehaviour
{
    public Transform player;
    public Transform[] obstacles;
    public Text statusText;

    public float survivalTime = 15f;
    public float playerSpeed = 6.5f;
    public float obstacleSpeed = 7.5f;

    private float timer;
    private float curveTimer;

    private float targetSway;
    private float currentSway;
    private float nextSwayTime;

    private float[] obstacleSpeeds;
    private bool gameEnded = false;

    void Start()
    {
        timer = survivalTime;

        obstacleSpeeds = new float[obstacles.Length];
        for (int i = 0; i < obstacles.Length; i++)
        {
            obstacleSpeeds[i] = obstacleSpeed + Random.Range(-0.5f, 1.5f);
        }

        ChangeCurve();
    }

    void Update()
    {
        if (gameEnded)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        // Cuenta atras
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            Camera.main.transform.localRotation = Quaternion.Euler(30f, 0f, 0f);
            EndGame("Has aguantado hasta la parada. Pulsa R para repetir.");
            return;
        }

        // Cambiar la curva cada cierto tiempo
        curveTimer -= Time.deltaTime;

        if (curveTimer <= 0f)
        {
            ChangeCurve();
        }

        currentSway = Mathf.Lerp(currentSway, targetSway, 3f * Time.deltaTime);
        Camera.main.transform.localRotation = Quaternion.Euler(30f, 0f, -currentSway * 1.8f);

        // Movimiento del jugador sumando el empuje del bus
        float inputX = Input.GetAxisRaw("Horizontal");
        float moveX = (inputX * playerSpeed) + currentSway;
        player.position += new Vector3(moveX * Time.deltaTime, 0f, 0f);

        if (Mathf.Abs(player.position.x) >= 2.5f)
        {
            EndGame("Te has estampado contra la pared. Pulsa R para reiniciar.");
            return;
        }

        // Mover maletas por el pasillo
        for (int i = 0; i < obstacles.Length; i++)
        {
            Vector3 pos = obstacles[i].position;
            pos.x = Mathf.Clamp(pos.x + (currentSway * 0.25f * Time.deltaTime), -2.1f, 2.1f);
            pos.z -= obstacleSpeeds[i] * Time.deltaTime;

            // Respawn de maletas
            if (pos.z < -8.5f)
            {
                pos.x = Random.Range(-2f, 2f);
                pos.z = Random.Range(9f, 12f);
                obstacleSpeeds[i] = obstacleSpeed + Random.Range(-0.5f, 1.5f);
            }

            obstacles[i].position = pos;

            if (Vector3.Distance(player.position, pos) < 0.9f)
            {
                EndGame("Has tropezado con el equipaje. Pulsa R para reiniciar.");
                return;
            }
        }

        string dirText = (targetSway > 0f) ? "Derecha" : "Izquierda";
        statusText.text = "Parada en: " + timer.ToString("F1") + " s | Curva: " + dirText;
    }

    void ChangeCurve()
    {
        if (targetSway >= 0f)
            targetSway = -Random.Range(1.2f, 2.2f);
        else
            targetSway = Random.Range(1.2f, 2.2f);

        curveTimer = Random.Range(2.2f, 3.8f);
    }

    void EndGame(string msg)
    {
        gameEnded = true;
        statusText.text = msg;
    }
}