using UnityEngine;

public class MovimientoFlecha : MonoBehaviour
{
    public float altura = 0.3f;
    public float velocidad = 1.5f;

    private Vector3 inicio;
    private float tiempo;

    void Start()
    {
        inicio = transform.localPosition;
    }

    void Update()
    {
        tiempo += Time.deltaTime * velocidad;
        float y = Mathf.PingPong(tiempo, altura);
        transform.localPosition = inicio + Vector3.up * y;
    }
}