using UnityEngine;

public class MetroCameraShake : MonoBehaviour
{
    private float intensidadTemblor;
    private float duracionTemblor;

    private MetroCameraFollow cameraFollow;
    void Start()
    {
        cameraFollow = GetComponent<MetroCameraFollow>();
    }

    public void IniciarTemblor(float intensidad, float duracion)
    {
        intensidadTemblor = intensidad;
        duracionTemblor = duracion;
    }
    void Update()
    {
        if (duracionTemblor > 0)
        {
            duracionTemblor -= Time.deltaTime;

            float movimientoX = Random.Range(-1f, 1f) * intensidadTemblor;
            float movimientoY = Random.Range(-1f, 1f) * intensidadTemblor;

            cameraFollow.desplazamientoTemblor = new Vector3(movimientoX, movimientoY, 0f);
        }else{
            cameraFollow.desplazamientoTemblor = Vector3.zero;
        }
    }
}
