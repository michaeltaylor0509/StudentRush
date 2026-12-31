using UnityEngine;

public class MetroObstacleManager : MonoBehaviour
{

    public GameObject prefabMaleta;
    public GameObject prefabMochila;
    public GameObject prefabPasajero;
    public GameObject prefabGrupoPasajeros;
    public Transform[] vagones;
    private float[] posicionesCarriles = { -1f, 0f, 1f };
    private float[] posicionesZ = { -5f, 0f, 5f };
    void Start()
    {
        for (int i = 0; i < vagones.Length; i++)
        {
            GenerarObstaculos(vagones[i], i);
        }
    }

    private void GenerarObstaculos(Transform vagon, int indiceVagon)
    {
        for (int i = 0; i < posicionesZ.Length; i++)
        {
            bool zonaPasajeros = (i == 0) || Random.Range(0, 10) < 3;
            int cantidadObstaculos = 2;

            int[] carrilesDisponibles = { 0, 1, 2 };

            for (int j = 0; j < cantidadObstaculos; j++)
            {
                int indiceAleatorio = Random.Range(0, carrilesDisponibles.Length);
                int carrilElegido = carrilesDisponibles[indiceAleatorio];
                carrilesDisponibles[indiceAleatorio] = carrilesDisponibles[carrilesDisponibles.Length - 1];
                System.Array.Resize(ref carrilesDisponibles, carrilesDisponibles.Length - 1);

                float posicionZ = indiceVagon == 0
                ? (i + 1) * 3f
                : posicionesZ[i];

                Vector3 posicion = new Vector3(
                    posicionesCarriles[carrilElegido],
                    0f,
                    posicionZ
                );

                int tipoObstaculo;

                if (zonaPasajeros)
                {
                    tipoObstaculo = Random.Range(2, 4);
                }
                else
                {
                    tipoObstaculo = Random.Range(0, 2);
                }

                GameObject prefabElegido = null;

                switch (tipoObstaculo)
                {
                    case 0:
                        prefabElegido = prefabMaleta;
                        break;

                    case 1:
                        prefabElegido = prefabMochila;
                        break;

                    case 2:
                        prefabElegido = prefabPasajero;
                        break;

                    case 3:
                        prefabElegido = prefabGrupoPasajeros;
                        break;
                }

                GameObject obstaculo = Instantiate(prefabElegido, vagon);

                obstaculo.transform.localPosition = posicion;
            }
        }
    }
}
