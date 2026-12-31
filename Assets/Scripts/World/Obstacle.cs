using UnityEngine;

// Obstáculo sólido (coche, bus, barrera...): va en un objeto con un Collider en modo trigger.
// - Si vas POR ENCIMA (saltando o subido al techo): no pasa nada.
// - Choque FRONTAL (vas en su carril): game over.
// - Choque LATERAL (te metes de lado): te resta segundos y te devuelve a tu carril.
// No se mueve por sí solo: va dentro de un prefab de calle y se mueve con ella.
public class Obstacle : MonoBehaviour
{
    public float penaltySeconds = 5f;      // lo que resta un choque lateral
    public float frontalTolerance = 0f;    // margen en X: más alto = más choques cuentan como frontales
    public float jumpMargin = 0.2f;        // si tus pies están a menos de esto del techo, cuentas como "encima"
    public bool alwaysFatal = false;       // marcar en barreras y cosas que siempre matan

    Collider col;   // el collider (trigger) del obstáculo
    bool hit;       // ya me golpeó una vez (el choque lateral solo cuenta una vez)

    // Reset se ejecuta al añadir el script: deja el collider como trigger automáticamente
    void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    void Awake()
    {
        col = GetComponent<Collider>();
    }

    // las calles se reutilizan: al volver a aparecer, el obstáculo vuelve a estar "limpio"
    void OnEnable()
    {
        hit = false;
    }

    void OnTriggerEnter(Collider other)
    {
        Check(other);
    }

    // Stay: por si entras desde arriba y luego caes dentro del coche
    void OnTriggerStay(Collider other)
    {
        Check(other);
    }

    void Check(Collider other)
    {
        if (hit || !other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying()) return;

        // ¿voy por encima? other.bounds.min.y = mis pies; col.bounds.max.y = el techo del obstáculo
        if (!alwaysFatal && other.bounds.min.y >= col.bounds.max.y - jumpMargin) return;

        // ¿frontal o lateral? Frontal si el centro del jugador está dentro del ancho del obstáculo
        float px = other.bounds.center.x;
        bool frontal = px >= col.bounds.min.x - frontalTolerance && px <= col.bounds.max.x + frontalTolerance;

        if (frontal || alwaysFatal)
        {
            gm.GameOver();
            return;
        }

        // lateral: resto segundos, empujo de vuelta al carril y no vuelvo a contar este obstáculo
        hit = true;
        gm.PenalizeTime(penaltySeconds);

        PlayerController pc = other.GetComponentInParent<PlayerController>();
        if (pc != null) pc.Rebound();
    }
}
