using UnityEngine;

public class PowerUpTiempo : MonoBehaviour
{
    public float spinSpeed = 120f;   // velocidad de giro del cubo en grados por segundo
    public float bonusSeconds = 5f;  // segundos extra que suma a la cuenta atrás al recogerlo

    Renderer rend; // referencia al componente del powerup
    Collider col;  // referencia al collider

    void Awake()
    {
        // obtiene y guarda las referencias una sola vez al crearse el objeto
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
    }

    void OnEnable()
    {
        // reactiva la visibilidad y la detección al aparecer o reutilizarse el cubo
        if (rend != null) rend.enabled = true;
        if (col != null) col.enabled = true;
    }

    void Update()
    {
        // gira el cubo sobre el eje vertical del mundo solo mientras sigue visible/activo
        if (rend != null && rend.enabled)
        {
            transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);
        }
    }

    void OnTriggerEnter(Collider other)
    {
        
        // ignora cualquier objeto que no tenga la etiqueta del jugador
        if (!other.CompareTag("Player")) return;

        // evita sumar tiempo si no existe GameManager o la partida no está activa
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying()) return;

        // suma los segundos extra al tiempo restante en GameManager
        GameManager.Instance.AddTime(bonusSeconds);

        // oculta el cubo y desactiva su collider para no recogerlo dos veces seguidas
        if (rend != null) rend.enabled = false;
        if (col != null) col.enabled = false;
    }
}

