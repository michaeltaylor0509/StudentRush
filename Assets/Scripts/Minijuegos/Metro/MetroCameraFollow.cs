
using UnityEngine;

public class MetroCameraFollow : MonoBehaviour
{
    public Transform jugador;

    private Vector3 desplazamiento = new Vector3(0f, 1.5f, -3f);

    public Vector3 desplazamientoTemblor;

    void LateUpdate()
    {
        transform.position = jugador.position + desplazamiento + desplazamientoTemblor;
    }
}
