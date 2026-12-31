using UnityEngine;

public class MetroTrainMovement : MonoBehaviour
{
    private float amplitudBalanceo = 0.12f;
    private float velocidadBalanceo = 3f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.localPosition;
    }

    void Update()
    {
        float movimientoX = Mathf.Sin(Time.time * velocidadBalanceo) * amplitudBalanceo;
        float movimientoY = Mathf.Sin(Time.time * velocidadBalanceo * 2f) * amplitudBalanceo;

        transform.localPosition = posicionInicial + new Vector3(movimientoX, movimientoY, 0f);
    }
}