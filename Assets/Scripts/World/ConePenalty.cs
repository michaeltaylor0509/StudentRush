using UnityEngine;

// Cono (y cosas parecidas): no mata, solo resta segundos una vez.
public class ConePenalty : MonoBehaviour
{
    public float penalty = 5f;       // segundos que resta
    private bool alreadyHit = false; // para que solo reste una vez

    // las calles se reutilizan: al volver a aparecer, el cono vuelve a penalizar
    private void OnEnable()
    {
        alreadyHit = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (alreadyHit || !other.CompareTag("Player"))
            return;

        if (GameManager.Instance == null || !GameManager.Instance.IsPlaying())
            return;

        alreadyHit = true;
        GameManager.Instance.PenalizeTime(penalty);
    }
}
