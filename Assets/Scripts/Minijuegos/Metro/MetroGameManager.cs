using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;
using System.Collections;

public class MetroGameManager : MonoBehaviour
{
    private float tiempoTranscurrido = 0f;
    private float tiempoPenalizacion = 0f;

    private bool instruccionesMostradas = false;

    private float posicionFinal = 50f;
    private bool partidaTerminada = false;

    private MetroPlayerController jugador;

    private float tiempoMensaje = 3f;
    private float temporizadorMensaje = 0f;

    public TMP_Text textoTemporizador;

    public TMP_Text textoEventos;

    void Start()
    {
        jugador = FindObjectOfType<MetroPlayerController>();
        textoEventos.text = "";
        ActualizarTexto();
    }

    void Update()
    {
        if (partidaTerminada)
        {
            return;
        }

        tiempoTranscurrido += Time.deltaTime;

        if (jugador.transform.position.z >= posicionFinal)
        {
            partidaTerminada = true;

            MostrarPenalizacionFinal();

            StartCoroutine(ReiniciarPartida());

            return;
        }

        ActualizarTexto();

        if (temporizadorMensaje > 0)
        {
            temporizadorMensaje -= Time.deltaTime;

            if (temporizadorMensaje <= 0)
            {
                textoEventos.text = "";
            }
        }
    }

    public void PerderTiempo(float cantidad)
    {
        if (partidaTerminada)
        {
            return;
        }

        tiempoPenalizacion += cantidad;
        ActualizarTexto();
    }

    private void ActualizarTexto()
    {
        textoTemporizador.text =
            "Tiempo transcurrido: " + Mathf.Ceil(tiempoTranscurrido) + " s\n" +
            "Tiempo extra por penalizaciones: " + Mathf.Ceil(tiempoPenalizacion) + " s";
    }

    private void MostrarPenalizacionFinal()
    {
        float tiempoTotal = tiempoPenalizacion + tiempoTranscurrido;

        textoTemporizador.text =
            "Penalización en Student Rush: +" +
            Mathf.Ceil(tiempoTotal) + " s";
    }

    public void MostrarAgarreCorrecto()
    {
        textoEventos.text = "¡Te has agarrado a la barra!";
        temporizadorMensaje = tiempoMensaje;
    }

    public void MostrarPenalizacionAgarre()
    {
        textoEventos.text = "¡No has conseguido agarrarte! +5 s de penalización";
        temporizadorMensaje = tiempoMensaje;
    }

    public void MostrarInstruccionesPrimerTemblor()
    {
        if (!instruccionesMostradas)
        {
            textoEventos.text = "¡Hay un temblor! Pulsa ESPACIO para intentar agarrarte a una barra cercana.";
            temporizadorMensaje = 3f;

            instruccionesMostradas = true;
        }
    }

    public void MostrarPenalizacionObstaculo()
    {
        textoEventos.text = "¡Has chocado con un obstáculo! +5 s de penalización";
        temporizadorMensaje = tiempoMensaje;
    }

    private IEnumerator ReiniciarPartida()
    {
        yield return new WaitForSecondsRealtime(4f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}