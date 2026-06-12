using UnityEngine;
using TMPro;
public class ResultadosPrácticaMR : MonoBehaviour
{
    public TextMeshProUGUI textoTiempoMR;
    public TextMeshProUGUI textoPuntajeMR;

    private float tiempoInicioMR;

    void Start()
    {
        tiempoInicioMR = Time.time;
    }

    public void MostrarResultadosMR(int puntajeFinal)
    {
        float tiempoTotal = Time.time - tiempoInicioMR;

        int minutos = Mathf.FloorToInt(tiempoTotal / 60);
        int segundos = Mathf.FloorToInt(tiempoTotal % 60);

        if (textoTiempoMR != null)
        {
            textoTiempoMR.text = "Tiempo total: " + minutos + " min " + segundos + " seg";
        }

        if (textoPuntajeMR != null)
        {
            textoPuntajeMR.text = "Puntaje total: " + puntajeFinal;
        }
    }
}