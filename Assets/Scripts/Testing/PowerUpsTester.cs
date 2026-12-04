using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

// Script de pruebas en Play Mode centrado únicamente en tu parte:
// GameManager (countdownTime, AddBonusScore, AddTime), PowerUpPuntos y PowerUpTiempo.
public class PowerUpsTester : MonoBehaviour
{
    [Header("Prefabs de prueba (opcionales)")]
    [Tooltip("Prefab de PowerUpPuntos para comprobar su configuracion de Collider/Trigger.")]
    public GameObject powerUpPuntosPrefab;

    [Tooltip("Prefab de PowerUpTiempo para comprobar su configuracion de Collider/Trigger.")]
    public GameObject powerUpTiempoPrefab;

    [Header("Ejecucion de pruebas")]
    [Tooltip("Tecla para lanzar todas las pruebas durante Play Mode.")]
    public KeyCode runTestsKey = KeyCode.T;

    [Tooltip("Si esta activo, lanza las pruebas automaticamente al iniciar la escena.")]
    public bool runOnStart = false;

    private int passedCount = 0; // contador de comprobaciones superadas
    private int failedCount = 0; // contador de comprobaciones con fallo

    void Start()
    {
        // Ejecuta las pruebas al arrancar si se ha marcado en el Inspector
        if (runOnStart)
        {
            StartCoroutine(RunPowerUpTests());
        }
    }

    void Update()
    {
        // Permite disparar la bateria de pruebas en cualquier momento durante Play Mode
        if (Keyboard.current != null && Keyboard.current.tKey.wasPressedThisFrame)
    {
        StartCoroutine(RunPowerUpTests());
    }
    }

    // Corrutina principal que ejecuta las pruebas sobre GameManager, prefabs y scripts de power-ups
    public IEnumerator RunPowerUpTests()
    {
        passedCount = 0;
        failedCount = 0;

        Debug.Log("=== INICIO TEST POWER-UPS (GAMEMANAGER / POWERUPPUNTOS / POWERUPTIEMPO) ===");

        // 1. Comprueba que existe GameManager.Instance en la escena
        GameManager gm = GameManager.Instance;
        Check(
            gm != null,
            "QA-PU01 GameManager.Instance disponible",
            "GameManager.Instance es null en la escena actual."
        );

        if (gm != null)
        {
            // 2. Comprueba AddBonusScore sin multiplicador (useMultiplier = false)
            double scoreBefore = gm.score;
            double testBonus = 500;
            gm.AddBonusScore(testBonus, false);
            yield return null; // espera un frame para observar el estado actualizado

            Check(
                System.Math.Abs(gm.score - (scoreBefore + testBonus)) < 0.0001,
                "QA-PU02 AddBonusScore(500, false) suma puntos sin multiplicador",
                $"Esperado {scoreBefore + testBonus}, obtenido {gm.score}."
            );

            // 3. Comprueba AddBonusScore con multiplicador (useMultiplier = true)
            double scoreBeforeMult = gm.score;
            double expectedWithMult = testBonus * gm.GetMultiplier();
            gm.AddBonusScore(testBonus, true);
            yield return null;

            Check(
                System.Math.Abs(gm.score - (scoreBeforeMult + expectedWithMult)) < 0.0001,
                "QA-PU03 AddBonusScore(500, true) aplica GetMultiplier()",
                $"Esperado {scoreBeforeMult + expectedWithMult}, obtenido {gm.score}."
            );

            // 4. Comprueba AddTime sumando segundos a countdownTime
            float timeBefore = gm.countdownTime;
            float addSec = 5f;
            gm.AddTime(addSec);
            yield return null;

            Check(
                Mathf.Abs(gm.countdownTime - (timeBefore + addSec)) < 0.01f,
                "QA-PU04 AddTime(5f) incrementa countdownTime",
                $"Esperado ~{timeBefore + addSec}, obtenido {gm.countdownTime}."
            );

            // 5. Comprueba que countdownTime disminuye al pasar el tiempo cuando IsPlaying() es true
            if (gm.IsPlaying())
            {
                float t1 = gm.countdownTime;
                yield return new WaitForSeconds(0.5f);
                float t2 = gm.countdownTime;

                Check(
                    t2 < t1,
                    "QA-PU05 Cuenta atras countdownTime desciende en partida activa",
                    $"En 0.5s paso de {t1} a {t2} (no disminuyo)."
                );
            }
            else
            {
                Debug.Log("[INFO] QA-PU05 Omitido en menu/pausa/game over (IsPlaying() == false).");
            }
        }

        // 6. Comprueba que el prefab de PowerUpPuntos tiene componente PowerUpPuntos y Collider en Trigger
        ValidatePowerUpComponentAndTrigger<PowerUpPuntos>(
            powerUpPuntosPrefab,
            "QA-PU06 Prefab PowerUpPuntos y Collider Trigger"
        );

        // 7. Comprueba que el prefab de PowerUpTiempo tiene componente PowerUpTiempo y Collider en Trigger
        ValidatePowerUpComponentAndTrigger<PowerUpTiempo>(
            powerUpTiempoPrefab,
            "QA-PU07 Prefab PowerUpTiempo y Collider Trigger"
        );

        // 8. Comprueba si hay instancias activas de PowerUpPuntos y PowerUpTiempo en los tramos de la escena
        PowerUpPuntos[] puntosInstances = FindObjectsByType<PowerUpPuntos>(FindObjectsSortMode.None);
        PowerUpTiempo[] tiempoInstances = FindObjectsByType<PowerUpTiempo>(FindObjectsSortMode.None);

        Check(
            puntosInstances.Length > 0 && tiempoInstances.Length > 0,
            "QA-PU08 Instancias de PowerUpPuntos y PowerUpTiempo presentes en escena",
            $"PowerUpPuntos encontrados: {puntosInstances.Length}, PowerUpTiempo encontrados: {tiempoInstances.Length}."
        );

        Debug.Log($"FIN TEST POWER-UPS -> OK: {passedCount} | FALLOS: {failedCount}");
    }

    // Verifica que el prefab asignado tiene el script esperado y un Collider con isTrigger = true
    private void ValidatePowerUpComponentAndTrigger<T>(GameObject prefab, string testLabel) where T : Component
    {
        if (prefab == null)
        {
            Check(false, testLabel, "No se ha asignado el prefab en el Inspector del runner.");
            return;
        }

        T comp = prefab.GetComponent<T>();
        if (comp == null) comp = prefab.GetComponentInChildren<T>();

        Collider col = prefab.GetComponent<Collider>();
        if (col == null) col = prefab.GetComponentInChildren<Collider>();

        bool valid = comp != null && col != null && col.isTrigger;
        string detail = comp == null
            ? $"Falta el componente {typeof(T).Name}."
            : col == null
                ? "Falta el Collider."
                : "El Collider no tiene el Trigger activado.";

        Check(valid, testLabel, detail);
    }

    // Registra en Console si una comprobacion pasa o falla sin detener el resto de pruebas
    private void Check(bool condition, string testName, string failMessage)
    {
        if (condition)
        {
            passedCount++;
            Debug.Log($"[PASA] {testName}");
        }
        else
        {
            failedCount++;
            Debug.LogWarning($"[FALLA] {testName} -> {failMessage}");
        }
    }
}
