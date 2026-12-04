using UnityEngine;

public class ConePenalty : MonoBehaviour
{
    public float penalty = 5f;
    private bool alreadyHit = false;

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