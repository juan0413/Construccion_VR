using UnityEngine;
using System.Collections;

public class ConstruccionManagerMR : MonoBehaviour
{
    [Header("Totales de elementos estructurales")]
    public int totalMuros = 4;
    public int totalVigasCimentacion = 3;
    public int totalVigasAmarre = 4;

    [Header("Referencia verificación de muros")]
    public MedidorMuros medidorMuros;

    [Header("Totales de aberturas")]
    public int totalPuertas = 1;
    public int totalVentanas = 4;

    [Header("Resultados")]
    public ResultadosPractica resultadosPractica;

    [Header("Audio Columnas Completadas")]
    public AudioClip sonidoColumnasCompletadas;
    public AudioSource audioSource;

    private bool audioMurosReproducido = false;
    private bool audioVigasCimentacionReproducido = false;
    private bool audioVigasAmarreReproducido = false;

    [Header("UI Panels")]
    public GameObject panelElementosEstructurales;
    public GameObject panelPuertasVentanas;
    public GameObject panelElementosCompletados;
    public GameObject panelSeleccionPisos;
    public GameObject panelCubierta;
    public GameObject panelEstructuralPiso2;
    public GameObject panelResultados;

    [Header("Cubierta")]
    public GameObject prefabCubierta;
    public Transform puntoSpawnCubierta;

    private bool cubiertaInstanciada = false;

    private bool estructuraCompletada = false;
    private bool aberturasCompletadas = false;
    private bool panelCompletadoMostrado = false;
    private bool flechasEliminadas = false;
    private bool esperandoVerificacionLongitud = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();

        audioSource.spatialBlend = 0f;

        panelElementosEstructurales?.SetActive(true);
        panelPuertasVentanas?.SetActive(false);
        panelCubierta?.SetActive(false);
        panelElementosCompletados?.SetActive(false);
        panelSeleccionPisos?.SetActive(false);
        panelEstructuralPiso2?.SetActive(false);
        panelResultados?.SetActive(false);
    }

    private void Update()
    {
        // 🔹 MUROS COMPLETADOS
        if (!audioMurosReproducido &&
            RegistroMuros.MurosColocados >= totalMuros)
        {
            audioMurosReproducido = true;

            Debug.Log($"Muros completados ({RegistroMuros.MurosColocados}/{totalMuros})");

            StartCoroutine(ReproducirAudioConDelay());
        }

        // 🔹 VIGAS DE CIMENTACIÓN COMPLETADAS
        if (!audioVigasCimentacionReproducido &&
            RegistroVigasCimentacion.VigasColocadas >= totalVigasCimentacion)
        {
            audioVigasCimentacionReproducido = true;

            Debug.Log($"Vigas de cimentación completadas ({RegistroVigasCimentacion.VigasColocadas}/{totalVigasCimentacion})");

            StartCoroutine(ReproducirAudioConDelay());
        }

        // 🔹 VIGAS DE AMARRE COMPLETADAS
        if (!audioVigasAmarreReproducido &&
            RegistroVigasAmarre.VigasAmarreColocadas >= totalVigasAmarre)
        {
            audioVigasAmarreReproducido = true;

            Debug.Log($"Vigas de amarre completadas ({RegistroVigasAmarre.VigasAmarreColocadas}/{totalVigasAmarre})");

            StartCoroutine(ReproducirAudioConDelay());
        }

        // 🔹 ELIMINAR FLECHAS
        if (!flechasEliminadas &&
            RegistroVigasCimentacion.VigasColocadas >= totalVigasCimentacion)
        {
            flechasEliminadas = true;

            GameObject[] flechas = GameObject.FindGameObjectsWithTag("Flecha");
            foreach (GameObject f in flechas)
                Destroy(f);
        }

        // 🔹 ACTIVAR VALIDACIÓN DE MUROS
        if (!esperandoVerificacionLongitud &&
            RegistroMuros.MurosColocados >= totalMuros)
        {
            esperandoVerificacionLongitud = true;
        }

        // 🔹 ESTRUCTURA COMPLETA
        if (!estructuraCompletada &&
            RegistroMuros.MurosColocados >= totalMuros &&
            RegistroVigasCimentacion.VigasColocadas >= totalVigasCimentacion &&
            RegistroVigasAmarre.VigasAmarreColocadas >= totalVigasAmarre)
        {
            bool validacionCorrecta = true;

            if (medidorMuros != null)
                validacionCorrecta = medidorMuros.murosValidados;

            if (validacionCorrecta)
            {
                estructuraCompletada = true;

                Debug.Log("ESTRUCTURA COMPLETA (Muros + Vigas)");

                panelElementosEstructurales?.SetActive(false);
                panelPuertasVentanas?.SetActive(true);
            }
        }

        // 🔹 ABERTURAS COMPLETADAS
        if (estructuraCompletada &&
            !aberturasCompletadas &&
            RegistroPuertas.PuertasColocadas >= totalPuertas &&
            RegistroVentanas.VentanasColocadas >= totalVentanas)
        {
            aberturasCompletadas = true;

            Debug.Log("Puertas y ventanas completadas");

            panelPuertasVentanas?.SetActive(false);
            panelElementosCompletados?.SetActive(true);
            panelCompletadoMostrado = true;
        }
    }

    private IEnumerator ReproducirAudioConDelay()
    {
        yield return new WaitForSeconds(6f);

        if (sonidoColumnasCompletadas != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoColumnasCompletadas);
        }
    }

    public void IniciarActividad3()
    {
        if (!panelCompletadoMostrado) return;

        panelElementosCompletados?.SetActive(false);
        panelSeleccionPisos?.SetActive(true);
    }

    public void SeleccionarPiso1()
    {
        panelSeleccionPisos?.SetActive(false);
        panelCubierta?.SetActive(true);
    }

    public void InstanciarCubiertaYFinalizar()
    {
        if (cubiertaInstanciada) return;

        if (prefabCubierta != null && puntoSpawnCubierta != null)
        {
            Instantiate(
                prefabCubierta,
                puntoSpawnCubierta.position,
                puntoSpawnCubierta.rotation
            );

            cubiertaInstanciada = true;
        }

        panelCubierta?.SetActive(false);
        panelResultados?.SetActive(true);

        int puntajeFinal =
            RegistroMuros.MurosColocados +
            RegistroVigasCimentacion.VigasColocadas +
            RegistroVigasAmarre.VigasAmarreColocadas +
            RegistroPuertas.PuertasColocadas +
            RegistroVentanas.VentanasColocadas;

        if (resultadosPractica != null)
        {
            resultadosPractica.MostrarResultados(puntajeFinal);
        }
    }
}