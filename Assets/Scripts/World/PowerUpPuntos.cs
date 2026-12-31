using UnityEngine;

public class PowerUpPuntos : MonoBehaviour
{
    public float spinSpeed = 120f;       // velocidad de giro del cubo en grados por segundo
    public double bonusPoints = 500;     // puntos extra que otorga al recogerlo
    public bool applyMultiplier = false; // si es true, aplica el multiplicador actual del GameManager

    Renderer rend; // referencia al componente del cubo
    Collider col;  // referencia al collider 

    void Awake()
    {
        // obtiene y guarda las referencias una sola vez al crearse el objeto
        rend = GetComponent<Renderer>();
        col = GetComponent<Collider>();
    }

    void OnEnable()
    {
        // reactiva la visibilidad y la deteccion al aparecer o reutilizarse el cubo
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
        // ignora cualquier objeto que no tenga la etiqueta de jugador
        if (!other.CompareTag("Player")) return;

        // evita sumar puntos si no existe GameManager o la partida no está activa
        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying()) return;

        // suma los puntos extra al marcador general
        GameManager.Instance.AddBonusScore(bonusPoints, applyMultiplier);

        // oculta el cubo y desactiva su collider para no recogerlo dos veces seguidas
        if (rend != null) rend.enabled = false;
        if (col != null) col.enabled = false;
    }
}

