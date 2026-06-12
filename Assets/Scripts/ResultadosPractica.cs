using UnityEngine;
using TMPro;

public class ResultadosPractica : MonoBehaviour
{
    public TextMeshProUGUI textoTiempo;
    public TextMeshProUGUI textoPuntaje;

    private float tiempoInicio;

    void Start()
    {
        tiempoInicio = Time.time;
    }

    public void MostrarResultados(int puntajeFinal)
    {
        float tiempoTotal = Time.time - tiempoInicio;

        int minutos = Mathf.FloorToInt(tiempoTotal / 60);
        int segundos = Mathf.FloorToInt(tiempoTotal % 60);

        if (textoTiempo != null)
        {
            textoTiempo.text = "Tiempo total: " + minutos + " min " + segundos + " seg";
        }

        if (textoPuntaje != null)
        {
            textoPuntaje.text = "Puntaje total: " + puntajeFinal;
        }
    }
}