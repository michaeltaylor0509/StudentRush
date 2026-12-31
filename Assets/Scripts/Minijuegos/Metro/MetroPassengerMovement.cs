using UnityEngine;

public class MetroPassengerMovement : MonoBehaviour
{
    private float velocidad = 1.5f;
    private float limiteIzquierdo = -1f;
    private float limiteDerecho = 1f;

    private int direccion = 1;

    void Update()
    {
        float movimiento = direccion * velocidad * Time.deltaTime;

        transform.Translate(movimiento, 0f, 0f, Space.Self);

        if (transform.localPosition.x >= limiteDerecho)
        {
            direccion = -1;
        }
        else if (transform.localPosition.x <= limiteIzquierdo)
        {
            direccion = 1;
        }
    }
}