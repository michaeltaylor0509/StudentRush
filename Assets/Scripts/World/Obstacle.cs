using UnityEngine;

// Va en cada collider (en trigger) de un coche, bus, barrera...
// Un vehículo lleva dos: uno Frontal (mata) y otro Lateral (quita segundos y te devuelve a tu carril).
// Si voy por encima (saltando o subido al techo) no pasa nada.
// No se mueve solo: va dentro de la calle y se mueve con ella.
public class Obstacle : MonoBehaviour {
    public enum Zone { Frontal, Lateral }

    public Zone zone = Zone.Frontal;   // Frontal = game over, Lateral = quita segundos
    public float penaltySeconds = 5f;  // segundos que quita un golpe lateral
    public float cooldown = 0.5f;      // tiempo que tarda en poder volver a penalizar
    public float jumpMargin = 0.2f;    // margen para saber si voy por encima del techo

    Collider col;        // el collider (trigger) de este objeto
    float nextHitTime;   // hasta que no pase este momento no vuelve a hacer daño

    // al añadir el script deja el collider en trigger solo
    void Reset() {
        GetComponent<Collider>().isTrigger = true;
    }

    void Awake() {
        col = GetComponent<Collider>();
    }

    // las calles se reutilizan, así que al volver a salir lo dejo limpio
    void OnEnable() {
        nextHitTime = 0f;
    }

    void OnTriggerEnter(Collider other) {
        Check(other);
    }

    // por si entro desde arriba y luego caigo dentro del coche
    void OnTriggerStay(Collider other) {
        Check(other);
    }

    void Check(Collider other) {
        if (!other.CompareTag("Player")) return;

        GameManager gm = GameManager.Instance;
        if (gm == null || !gm.IsPlaying()) return;

        // si mis pies están por encima del techo voy saltando o subido, no pasa nada
        if (other.bounds.min.y >= col.bounds.max.y - jumpMargin) return;

        // choque frontal: se acaba
        if (zone == Zone.Frontal) {
            gm.GameOver();
            return;
        }

        // choque lateral: quito segundos y vuelvo a mi carril, con un poco de espera entre golpes
        if (Time.time < nextHitTime) return;
        nextHitTime = Time.time + cooldown;

        gm.PenalizeTime(penaltySeconds);

        PlayerController pc = other.GetComponentInParent<PlayerController>();
        if (pc != null) pc.Rebound();
    }
}
