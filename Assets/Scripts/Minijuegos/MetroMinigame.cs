using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;          // Input System (Keyboard.current)
using UnityEngine.SceneManagement;

public class MetroMinigame : MonoBehaviour
{
    public Transform player;
    public Transform leftDoor;
    public Transform rightDoor;
    public Transform[] passengers;

    public Text statusText;

    public float playerSpeed = 6f;
    public float doorOpenDuration = 5f;
    public float doorWidth = 2.2f;
    public float doorCloseSpeed = 18f;

    public string returnScene = "Prototype"; // escena a la que se vuelve
    public float returnDelay = 2.5f;         // segundos que se ve el mensaje al ganar antes de volver

    private float timer;
    private float doorZ;

    private bool gameEnded = false;
    private bool closeDoors = false;
    private bool won = false;                // true si has entrado al vagon a tiempo
    private float returnTimer;               // cuenta atras para volver tras ganar

    private Vector3 leftClosedPos;
    private Vector3 rightClosedPos;

    private Vector3 leftOpenPos;
    private Vector3 rightOpenPos;

    private float[] passengerSpeeds;
    private float[] passengerOffsets;
    private float[] passengerRanges;

    void Start()
    {
        timer = doorOpenDuration;
        doorZ = leftDoor.position.z;
        float halfWidth = leftDoor.localScale.x / 2f;

        // Posicion cerrada
        leftClosedPos = new Vector3(-halfWidth, leftDoor.position.y, doorZ);
        rightClosedPos = new Vector3(halfWidth, rightDoor.position.y, doorZ);

        // Posicion abierta
        leftOpenPos = leftClosedPos + new Vector3(-doorWidth / 2f, 0f, 0f);
        rightOpenPos = rightClosedPos + new Vector3(doorWidth / 2f, 0f, 0f);

        leftDoor.position = leftOpenPos;
        rightDoor.position = rightOpenPos;

        // Inicializar movimiento para cada pasajero
        passengerSpeeds = new float[passengers.Length];
        passengerOffsets = new float[passengers.Length];
        passengerRanges = new float[passengers.Length];

        for (int i = 0; i < passengers.Length; i++)
        {
            passengerSpeeds[i] = Random.Range(2.0f, 3.8f);
            passengerOffsets[i] = Random.Range(0f, 10f);
            passengerRanges[i] = Random.Range(2.6f, 3.6f);
        }
    }

    void Update()
    {
        // teclado actual (puede ser null si no hay teclado conectado)
        Keyboard kb = Keyboard.current;

        // Cierre de puertas
        if (closeDoors)
        {
            leftDoor.position = Vector3.MoveTowards(leftDoor.position, leftClosedPos, doorCloseSpeed * Time.deltaTime);
            rightDoor.position = Vector3.MoveTowards(rightDoor.position, rightClosedPos, doorCloseSpeed * Time.deltaTime);
        }

        if (gameEnded)
        {
            // si has ganado, volvemos solos tras unos segundos
            if (won)
            {
                returnTimer -= Time.deltaTime;
                if (returnTimer <= 0f)
                {
                    ReturnToMain();
                    return;
                }
            }

            // R = reiniciar minijuego
            if (kb != null && kb.rKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }

            // Enter = volver ya al juego principal (ganes o pierdas)
            if (kb != null && (kb.enterKey.wasPressedThisFrame || kb.numpadEnterKey.wasPressedThisFrame))
            {
                ReturnToMain();
            }
            return;
        }

        MovePlayer();
        MovePassengers();

        // Victoria
        if (player.position.z >= doorZ)
        {
            EndGame("Has entrado al metro a tiempo. Volviendo...", true);
            return;
        }

        // Cuenta atras
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            timer = 0f;
            closeDoors = true;
            EndGame("Puertas cerradas. Has perdido el metro. Pulsa R para reiniciar o Enter para volver.", false);
            return;
        }

        statusText.text = "Entra al vagon. Las puertas se cierran en: " + timer.ToString("F1") + " s";
    }

    void MovePlayer()
    {
        Keyboard kb = Keyboard.current;

        // ejes: -1 / 0 / +1 con WASD o flechas (sustituye a Input.GetAxisRaw)
        float moveX = 0f;
        float moveZ = 0f;

        if (kb != null)
        {
            if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
            if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
            if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;
            if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
        }

        Vector3 direction = new Vector3(moveX, 0f, moveZ).normalized;
        Vector3 nextPosition = player.position + direction * playerSpeed * Time.deltaTime;

        // Limites laterales del anden
        nextPosition.x = Mathf.Clamp(nextPosition.x, -4f, 4f);
        nextPosition.z = Mathf.Clamp(nextPosition.z, -9f, 8.5f);

        // Colision con las puertas
        float wallZ = doorZ - 0.65f;
        float halfGap = doorWidth / 2f - 0.35f;

        if (player.position.z <= wallZ && nextPosition.z > wallZ)
        {
            if (Mathf.Abs(nextPosition.x) > halfGap)
            {
                nextPosition.z = wallZ;
            }
        }

        player.position = nextPosition;
    }

    void MovePassengers()
    {
        for (int i = 0; i < passengers.Length; i++)
        {
            if (passengers[i] != null)
            {
                float x = Mathf.Sin(Time.time * passengerSpeeds[i] + passengerOffsets[i]) * passengerRanges[i];
                passengers[i].position = new Vector3(x, passengers[i].position.y, passengers[i].position.z);

                if (Vector3.Distance(player.position, passengers[i].position) < 0.9f)
                {
                    player.position = new Vector3(
                        player.position.x,
                        player.position.y,
                        Mathf.Max(-9f, player.position.z - 1.5f)
                    );
                }
            }
        }
    }

    // win = true si has llegado al vagon antes de que cierren las puertas
    void EndGame(string message, bool win)
    {
        gameEnded = true;
        won = win;
        returnTimer = returnDelay;
        statusText.text = message;
    }

    // vuelve a la escena principal sin menu y sin que la puerta salga otra vez
    void ReturnToMain()
    {
        GameManager.skipMenu = true;
        MinigameEntrance.returningFromMinigame = true;
        SceneManager.LoadScene(returnScene);
    }
}