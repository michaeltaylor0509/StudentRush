using UnityEngine;

public class MetroDoorController : MonoBehaviour
{
    public Transform puertaIzquierda;
    public Transform puertaDerecha;

    private Vector3 posicionInicialIzquierda;
    private Vector3 posicionInicialDerecha;

    private float distanciaApertura = 0.9f;
    private float velocidadApertura = 2f;

    private bool puertasAbiertas = false;

    void Start()
    {
        posicionInicialIzquierda = puertaIzquierda.localPosition;
        posicionInicialDerecha = puertaDerecha.localPosition;
    }

    void Update()
    {
        Vector3 destinoIzquierda = puertasAbiertas
            ? posicionInicialIzquierda + Vector3.left * distanciaApertura
            : posicionInicialIzquierda;

        Vector3 destinoDerecha = puertasAbiertas
            ? posicionInicialDerecha + Vector3.right * distanciaApertura
            : posicionInicialDerecha;

        puertaIzquierda.localPosition = Vector3.MoveTowards(
            puertaIzquierda.localPosition,
            destinoIzquierda,
            velocidadApertura * Time.deltaTime
        );

        puertaDerecha.localPosition = Vector3.MoveTowards(
            puertaDerecha.localPosition,
            destinoDerecha,
            velocidadApertura * Time.deltaTime
        );
    }

    public void AbrirPuertas()
    {
        puertasAbiertas = true;
    }

    public void CerrarPuertas()
    {
        puertasAbiertas = false;
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("Player"))
        {
            AbrirPuertas();
        }
    }
}
