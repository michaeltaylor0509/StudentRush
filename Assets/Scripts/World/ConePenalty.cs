using UnityEngine;

// Cono: no mata, solo quita segundos una vez.
public class ConePenalty : MonoBehaviour {
    public float penalty = 5f;       // segundos que quita
    private bool alreadyHit = false; // para que solo quite una vez

    // las calles se reutilizan, así que al volver a salir el cono vuelve a valer
    private void OnEnable() {
        alreadyHit = false;
    }

    private void OnTriggerEnter(Collider other) {
        if (alreadyHit || !other.CompareTag("Player")) return;

        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying()) return;

        alreadyHit = true;
        GameManager.Instance.PenalizeTime(penalty);
    }
}
