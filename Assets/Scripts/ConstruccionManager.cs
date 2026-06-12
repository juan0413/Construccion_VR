using UnityEngine;
using System.Collections;

public class ConstruccionManager : MonoBehaviour
{
    [Header("Totales de elementos estructurales")]
    public int totalColumnas = 5;
    public int totalMuros = 5;
    public int totalVigasCimentacion = 3;
    public int totalVigasAmarre = 5;

    [Header("Referencia verificación de muros")]
    public MedidorMuros medidorMuros;

    [Header("Totales de aberturas")]
    public int totalPuertas = 3;
    public int totalVentanas = 4;

    [Header("Resultados")]
    public ResultadosPractica resultadosPractica;

    [Header("Audio Columnas Completadas")]
    public AudioClip sonidoColumnasCompletadas;
    public AudioSource audioSource;

    private bool audioColumnasReproducido = false;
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
    private bool piso2Activado = false;
    private bool esperandoVerificacionLongitud = false;
    
    [Header("Prefabs para Piso 2")]
	public GameObject[] elementosSegundoPiso;
	public Transform[] zonasSpawnPiso2;

	[Header("Totales Piso 2")]
	public int murosPiso2 = 3;
	public int vigasAmarrePiso2 = 2;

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
        if (!audioColumnasReproducido &&
            RegistroColumnas.ColumnasColocadas >= totalColumnas)
        {
            audioColumnasReproducido = true;
            StartCoroutine(ReproducirAudioColumnasConDelay());
        }

        if (!audioMurosReproducido &&
            RegistroMuros.MurosColocados >= totalMuros)
        {
            audioMurosReproducido = true;
            StartCoroutine(ReproducirAudioColumnasConDelay());
        }

        if (!audioVigasCimentacionReproducido &&
            RegistroVigasCimentacion.VigasColocadas >= totalVigasCimentacion)
        {
            audioVigasCimentacionReproducido = true;
            StartCoroutine(ReproducirAudioColumnasConDelay());
        }

        if (!audioVigasAmarreReproducido &&
            RegistroVigasAmarre.VigasAmarreColocadas >= totalVigasAmarre)
        {
            audioVigasAmarreReproducido = true;
            StartCoroutine(ReproducirAudioColumnasConDelay());
        }

        if (!flechasEliminadas &&
            RegistroVigasCimentacion.VigasColocadas >= totalVigasCimentacion)
        {
            flechasEliminadas = true;

            GameObject[] flechas = GameObject.FindGameObjectsWithTag("Flecha");
            foreach (GameObject f in flechas)
                Destroy(f);
        }

        if (!esperandoVerificacionLongitud &&
            RegistroMuros.MurosColocados >= totalMuros)
        {
            esperandoVerificacionLongitud = true;
        }

        if (!estructuraCompletada &&
            RegistroColumnas.ColumnasColocadas >= totalColumnas &&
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

                panelElementosEstructurales?.SetActive(false);
                panelPuertasVentanas?.SetActive(true);
            }
        }

        if (estructuraCompletada &&
            !aberturasCompletadas &&
            RegistroPuertas.PuertasColocadas >= totalPuertas &&
            RegistroVentanas.VentanasColocadas >= totalVentanas)
        {
            aberturasCompletadas = true;

            panelPuertasVentanas?.SetActive(false);
            panelElementosCompletados?.SetActive(true);
            panelCompletadoMostrado = true;
        }
    }

    private IEnumerator ReproducirAudioColumnasConDelay()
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
            RegistroColumnas.ColumnasColocadas +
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
    public void SeleccionarPiso2()
	{
    panelSeleccionPisos?.SetActive(false);
    panelElementosEstructurales?.SetActive(true);
    panelEstructuralPiso2?.SetActive(true);

    if (!piso2Activado)
    {
        totalMuros += murosPiso2;
        totalVigasAmarre += vigasAmarrePiso2;

        piso2Activado = true;
    }

    InstanciarElemento[] instanciadores = FindObjectsOfType<InstanciarElemento>();

    foreach (InstanciarElemento inst in instanciadores)
    {
        inst.CambiarAPiso2();
    }

    for (int i = 0; i < elementosSegundoPiso.Length; i++)
    {
        if (i < zonasSpawnPiso2.Length)
        {
            GameObject obj = Instantiate(
                elementosSegundoPiso[i],
                zonasSpawnPiso2[i].position,
                zonasSpawnPiso2[i].rotation
            );

            obj.name = "Piso2_" + i;
        }
    }
	}
}