using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public static class RegistroVigasAmarre
{
    public static int VigasAmarreColocadas = 0;
}

public class ZonaVigaAmarre : MonoBehaviour
{
    [Header("Configuración de Zona")]
    public TipoElemento.Tipo tipoEsperado = TipoElemento.Tipo.ObjetoVigaAmarre;
    public string nombreEsperado = "ObjetoVigaAmarre";

    public Transform puntoSnap;
    public float toleranciaPosicion = 0.01f;
    public float toleranciaRotacion = 5f;

    [Header("Materiales")]
    public Material matRojo;
    public Material matAmarillo;
    public Material matVerde;
    public Material matOriginal;

    [Header("Audio Feedback")]
    public AudioClip sonidoVerde;
    public AudioClip sonidoRojo;
    public AudioSource audioSource;

    [Header("UI Puntaje")]
    public GameObject panelPuntaje;
    public TextMeshProUGUI txtTotal;
    public TextMeshProUGUI textoPuntaje;

    [Header("UI Vigas de Amarre")]
    public TextMeshProUGUI txtVigasAmarre;
    public int vigasAmarreTotales = 5;

    private Renderer rend;
    private GameObject objetoDentro;
    private Coroutine revertirCoroutine;
    private Coroutine sonidoVerdeCoroutine;
    private Coroutine sonidoRojoCoroutine;

    private bool yaEstaCorrectamentePosicionado = false;
    private bool puntajeVerdeSumado = false;
    private bool puntajeAmarilloSumado = false;
    private bool puntajeRojoRestado = false;
    private bool vigaContada = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;

        var interactables = FindObjectsOfType<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();
        foreach (var interactable in interactables)
        {
            interactable.selectEntered.AddListener(OnGrab);
            interactable.selectExited.AddListener(OnRelease);
        }

        if (panelPuntaje != null)
            panelPuntaje.SetActive(true);

        ActualizarPuntajeEnPantalla();
        ActualizarVigasEnPantalla();
    }

    private void OnTriggerStay(Collider other)
    {
        var tipo = other.GetComponent<TipoElemento>();
        if (tipo == null || tipo.tipo != tipoEsperado) return;
        if (!string.IsNullOrEmpty(nombreEsperado) && !other.name.Contains(nombreEsperado)) return;

        objetoDentro = other.gameObject;
        rend = objetoDentro.GetComponent<Renderer>();
        if (rend == null) return;

        float distancia = Vector3.Distance(objetoDentro.transform.position, puntoSnap.position);
        float rotacion = Quaternion.Angle(objetoDentro.transform.rotation, puntoSnap.rotation);

        if (!yaEstaCorrectamentePosicionado && distancia < toleranciaPosicion && rotacion < toleranciaRotacion)
        {
            yaEstaCorrectamentePosicionado = true;
            objetoDentro.transform.position = puntoSnap.position;

            CambiarMaterial(matVerde);

            if (!vigaContada)
            {
                RegistroVigasAmarre.VigasAmarreColocadas++;
                vigaContada = true;
                ActualizarVigasEnPantalla();
            }

            if (revertirCoroutine != null)
                StopCoroutine(revertirCoroutine);
            revertirCoroutine = StartCoroutine(RevertirMaterialDespuésDe(4f));
        }
        else if (distancia >= toleranciaPosicion || rotacion >= toleranciaRotacion)
        {
            CambiarMaterial(matAmarillo);
            yaEstaCorrectamentePosicionado = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var tipo = other.GetComponent<TipoElemento>();
        if (tipo == null || tipo.tipo != tipoEsperado) return;
        if (!string.IsNullOrEmpty(nombreEsperado) && !other.name.Contains(nombreEsperado)) return;

        if (revertirCoroutine != null)
            StopCoroutine(revertirCoroutine);

        CambiarMaterial(matRojo);
        objetoDentro = null;
        yaEstaCorrectamentePosicionado = false;

        puntajeVerdeSumado = false;
        puntajeAmarilloSumado = false;
        puntajeRojoRestado = false;

        if (vigaContada)
        {
            RegistroVigasAmarre.VigasAmarreColocadas--;
            vigaContada = false;
            ActualizarVigasEnPantalla();
        }
    }

    private IEnumerator RevertirMaterialDespuésDe(float segundos)
    {
        yield return new WaitForSeconds(segundos);

        if (rend != null)
            rend.material = matOriginal;
    }

    private void CambiarMaterial(Material mat)
    {
        if (rend == null) return;
        if (rend.material == mat) return;

        rend.material = mat;

        if (mat == matVerde && !puntajeVerdeSumado)
        {
            if (sonidoVerde != null && audioSource != null)
                sonidoVerdeCoroutine = StartCoroutine(ReproducirSonidoVerdeYSumarPuntaje(2f));
        }
        else if (mat == matAmarillo && !puntajeAmarilloSumado)
        {
            SumarPuntos(10);
            puntajeAmarilloSumado = true;
        }
        else if (mat == matRojo && !puntajeRojoRestado)
        {
            if (sonidoRojo != null)
                sonidoRojoCoroutine = StartCoroutine(ReproducirSonidoRojoYRestarPuntaje(1f));
        }
    }

    private IEnumerator ReproducirSonidoVerdeYSumarPuntaje(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && sonidoVerde != null)
            audioSource.PlayOneShot(sonidoVerde);

        SumarPuntos(10);
        puntajeVerdeSumado = true;
    }

    private IEnumerator ReproducirSonidoRojoYRestarPuntaje(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && sonidoRojo != null)
            audioSource.PlayOneShot(sonidoRojo);

        RestarPuntos(10);
        puntajeRojoRestado = true;
    }

    private void SumarPuntos(int cantidad)
    {
        PuntajeGlobal.puntaje += cantidad;
        ActualizarPuntajeEnPantalla();
    }

    private void RestarPuntos(int cantidad)
    {
        PuntajeGlobal.puntaje -= cantidad;
        ActualizarPuntajeEnPantalla();
    }

    private void ActualizarPuntajeEnPantalla()
    {
        if (panelPuntaje != null && !panelPuntaje.activeSelf)
            panelPuntaje.SetActive(true);

        if (txtTotal != null)
            txtTotal.text = "Puntos Totales: " + PuntajeGlobal.puntaje;
    }

    private void ActualizarVigasEnPantalla()
    {
        if (txtVigasAmarre != null)
            txtVigasAmarre.text =
                "Vigas de Amarre: " + RegistroVigasAmarre.VigasAmarreColocadas + "/" + vigasAmarreTotales;
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        GameObject obj = args.interactableObject.transform.gameObject;
        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null && tipo.tipo == tipoEsperado)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.material = matRojo;
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        GameObject obj = args.interactableObject.transform.gameObject;
        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null && tipo.tipo == tipoEsperado && objetoDentro != obj)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.material = matOriginal;
        }
    }
}
