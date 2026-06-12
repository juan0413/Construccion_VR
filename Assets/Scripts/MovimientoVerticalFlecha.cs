using UnityEngine;

public class MovimientoVerticalFlecha : MonoBehaviour
{
    public float altura = 0.3f;
    public float velocidad = 1f;

    private Vector3 posicionInicial;

    void Start()
    {
        posicionInicial = transform.position;
    }

    void Update()
    {
        float desplazamiento = Mathf.Sin(Time.time * velocidad) * altura;
        transform.position = posicionInicial + Vector3.up * desplazamiento;
    }
}