using UnityEngine;
using System.Collections.Generic;

public class MetroPlayerController : MonoBehaviour
{
    private HashSet<GameObject> obstaculosImpactados = new HashSet<GameObject>();
    public float velocidadCambioCarril = 5f;
    public float velocidadAvance = 20f;
    public int carrilActual = 1;
    private Rigidbody rigidbody;
    public Transform modeloJugador;
    public float[] posicionesCarriles = { -1f, 0f, 1f };
    public bool cercaDeBarra = false;
    public float posicionBarra = 0f;
    public bool eventoTemblorActivo = false;
    public float tiempoReaccion;

    public bool tambaleandose = false;
    public float duracionTambaleo = 0.5f;
    public float tiempoTambaleo = 0f;
    public float intensidadTambaleo = 15f;

    public bool agarrandose = false;
    public float tiempoAgarre = 0f;
    public float duracionAgarre = 0.4f;
    public float inclinacionObjetivo;
    private Quaternion rotacionInicialModelo;
    private MetroGameManager gameManager;

    public void Start()
    {
        rigidbody = GetComponent<Rigidbody>();
        gameManager = FindObjectOfType<MetroGameManager>();
        rotacionInicialModelo = modeloJugador.localRotation;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (carrilActual > 0)
            {
                carrilActual--;
            }
        }

        if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (carrilActual < 2)
            {
                carrilActual++;
            }
        }

        if (eventoTemblorActivo)
        {
            tiempoReaccion -= Time.deltaTime;

            if (Input.GetKeyDown(KeyCode.Space) && cercaDeBarra)
            {
                eventoTemblorActivo = false;

                IniciarAnimacionAgarre();
                gameManager.MostrarAgarreCorrecto();
            }
            else if (tiempoReaccion <= 0)
            {
                eventoTemblorActivo = false;

                gameManager.PerderTiempo(5f);
                gameManager.MostrarPenalizacionAgarre();

                IniciarTambaleo();
            }
        }

        Tambalear();
        AnimacionAgarre();
    }

    void FixedUpdate()
    {
        float MovimientoZ = 0f;

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            MovimientoZ = velocidadAvance;
        }

        Vector3 destino = new Vector3(posicionesCarriles[carrilActual], rigidbody.position.y, rigidbody.position.z + MovimientoZ * Time.fixedDeltaTime);

        Vector3 nuevaPos = Vector3.MoveTowards(rigidbody.position, destino, velocidadCambioCarril * Time.fixedDeltaTime);

        rigidbody.MovePosition(nuevaPos);
    }

    private void OnTriggerEnter(Collider otro)
    {
        if (otro.CompareTag("ZonaAgarrarse"))
        {
            cercaDeBarra = true;
            posicionBarra = otro.transform.position.x;
        }
    }

    private void OnTriggerExit(Collider otro)
    {
        if (otro.CompareTag("ZonaAgarrarse"))
        {
            cercaDeBarra = false;
        }
    }

    public void IniciarEventoTemblor(float duracion)
    {
        eventoTemblorActivo = true;
        tiempoReaccion = duracion;
    }

    private void Tambalear()
    {
        if (tambaleandose)
        {
            tiempoTambaleo += Time.deltaTime;

            float inclinacion = Mathf.Sin(tiempoTambaleo * 25f) * intensidadTambaleo;

            modeloJugador.localRotation = rotacionInicialModelo *
                Quaternion.Euler(0f, 0f, inclinacion);

            if (tiempoTambaleo >= duracionTambaleo)
            {
                tambaleandose = false;
                modeloJugador.localRotation = rotacionInicialModelo;
            }
        }
    }

    public void IniciarTambaleo()
    {
        if (tambaleandose)
        {
            return;
        }

        tambaleandose = true;
        tiempoTambaleo = 0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Transform objeto = collision.transform;
        Transform obstaculoPrincipal = null;

        while (objeto != null)
        {
            if (objeto.CompareTag("Obstaculo"))
            {
                obstaculoPrincipal = objeto;
            }

            objeto = objeto.parent;
        }

        if (obstaculoPrincipal != null)
        {
            GameObject obstaculo = obstaculoPrincipal.gameObject;

            if (obstaculosImpactados.Add(obstaculo))
            {
                gameManager.PerderTiempo(5f);
                IniciarTambaleo();

                gameManager.MostrarPenalizacionObstaculo();
            }
        }
    }

    public void IniciarAnimacionAgarre()
    {
        if (posicionBarra < -2f)
        {
            inclinacionObjetivo = 25f;
        }
        else if (posicionBarra > 2f)
        {
            inclinacionObjetivo = -25f;
        }
        else
        {
            if (carrilActual == 0)
            {
                inclinacionObjetivo = -25f;
            }
            else if (carrilActual == 2)
            {
                inclinacionObjetivo = 25f;
            }
            else
            {
                inclinacionObjetivo = Random.value < 0.5f ? -25f : 25f;
            }
        }

        agarrandose = true;
        tiempoAgarre = 0f;
    }

    private void AnimacionAgarre()
    {
        if (agarrandose)
        {
            tiempoAgarre += Time.deltaTime;

            float inclinacion = Mathf.Lerp(
                0f,
                inclinacionObjetivo,
                tiempoAgarre / duracionAgarre
            );

            modeloJugador.localRotation =
                rotacionInicialModelo * Quaternion.Euler(0f, 0f, inclinacion);

            if (tiempoAgarre >= duracionAgarre)
            {
                agarrandose = false;
                modeloJugador.localRotation = rotacionInicialModelo;
            }
        }
    }
}
