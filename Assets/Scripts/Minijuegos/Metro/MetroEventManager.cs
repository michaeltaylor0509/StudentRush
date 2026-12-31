using UnityEngine;

public class MetroEventManager : MonoBehaviour
{
    private float tiempoMinimo = 8f;
    private float tiempoMaximo = 15f;

    private float tiempoRestante;

    private MetroCameraShake cameraShake;

    private MetroPlayerController jugador;

    void Start()
    {
        cameraShake = FindObjectOfType<MetroCameraShake>();
        jugador = FindObjectOfType<MetroPlayerController>();

        tiempoRestante = Random.Range(tiempoMinimo, tiempoMaximo);
    }

    void Update()
    {
        tiempoRestante -= Time.deltaTime;

        if (tiempoRestante <= 0)
        {
            cameraShake.IniciarTemblor(0.15f, 2f);

            jugador.IniciarEventoTemblor(2f);


            FindObjectOfType<MetroGameManager>().MostrarInstruccionesPrimerTemblor();


            tiempoRestante = Random.Range(tiempoMinimo, tiempoMaximo);
        }
    }

}

