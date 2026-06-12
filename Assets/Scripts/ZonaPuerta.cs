using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public static class RegistroPuertas
{
    public static int PuertasColocadas = 0;
}

public class ZonaPuerta : MonoBehaviour
{
    [Header("Configuración de Zona")]
    public TipoElemento.Tipo tipoEsperado = TipoElemento.Tipo.ObjetoPuerta;
    public string nombreEsperado = "PuertaVivienda";

    [Header("Snap")]
    public Transform puntoSnap;
    public float toleranciaPosicion = 0.02f;
    public float toleranciaRotacion = 5f;

    [Header("Materiales")]
    public Material matRojo;
    public Material matAmarillo;
    public Material matVerde;
    public Material matOriginal;

    [Header("Audio")]
    public AudioClip sonidoVerde;
    public AudioClip sonidoRojo;
    public AudioSource audioSource;

    [Header("UI Puntaje")]
    public GameObject panelPuntaje;
    public TextMeshProUGUI txtTotal;

    [Header("UI Puertas")]
    public TextMeshProUGUI txtPuertas;
    public int puertasTotales = 3;

    private Renderer rend;
    private GameObject objetoDentro;
    private Coroutine revertirCoroutine;

    private bool yaEstaCorrectamentePosicionada = false;
    private bool puntajeVerdeSumado = false;
    private bool puntajeAmarilloSumado = false;
    private bool puntajeRojoRestado = false;
    private bool puertaContada = false;

    private void Start()
    {
        if (audioSource == null)
            audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.spatialBlend = 0f;

        var interactables =
            FindObjectsOfType<UnityEngine.XR.Interaction.Toolkit.Interactables.XRGrabInteractable>();

        foreach (var interactable in interactables)
        {
            interactable.selectEntered.AddListener(OnGrab);
            interactable.selectExited.AddListener(OnRelease);
        }

        if (panelPuntaje != null)
            panelPuntaje.SetActive(true);

        ActualizarPuertasEnPantalla();
        ActualizarPuntajeEnPantalla();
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

        if (!yaEstaCorrectamentePosicionada &&
            distancia < toleranciaPosicion &&
            rotacion < toleranciaRotacion)
        {
            yaEstaCorrectamentePosicionada = true;

            objetoDentro.transform.position = puntoSnap.position;
            objetoDentro.transform.rotation = puntoSnap.rotation;

            CambiarMaterial(matVerde);

            if (!puertaContada)
            {
                RegistroPuertas.PuertasColocadas++;
                puertaContada = true;
                ActualizarPuertasEnPantalla();
            }

            if (revertirCoroutine != null)
                StopCoroutine(revertirCoroutine);

            revertirCoroutine = StartCoroutine(RevertirMaterialDespuésDe(4f));
        }
        else if (distancia >= toleranciaPosicion || rotacion >= toleranciaRotacion)
        {
            CambiarMaterial(matAmarillo);
            yaEstaCorrectamentePosicionada = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var tipo = other.GetComponent<TipoElemento>();
        if (tipo == null || tipo.tipo != tipoEsperado) return;

        if (revertirCoroutine != null)
            StopCoroutine(revertirCoroutine);

        CambiarMaterial(matRojo);
        objetoDentro = null;

        yaEstaCorrectamentePosicionada = false;
        puntajeVerdeSumado = false;
        puntajeAmarilloSumado = false;
        puntajeRojoRestado = false;

        if (puertaContada)
        {
            RegistroPuertas.PuertasColocadas--;
            puertaContada = false;
            ActualizarPuertasEnPantalla();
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
            StartCoroutine(SumarPuntosVerde(2f));
        }
        else if (mat == matAmarillo && !puntajeAmarilloSumado)
        {
            SumarPuntos(2);
            puntajeAmarilloSumado = true;
        }
        else if (mat == matRojo && !puntajeRojoRestado)
        {
            StartCoroutine(RestarPuntosRojo(1f));
        }
    }

    private IEnumerator SumarPuntosVerde(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (sonidoVerde != null)
            audioSource.PlayOneShot(sonidoVerde);

        SumarPuntos(10);
        puntajeVerdeSumado = true;
    }

    private IEnumerator RestarPuntosRojo(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (sonidoRojo != null)
            audioSource.PlayOneShot(sonidoRojo);

        RestarPuntos(15);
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
        if (txtTotal != null)
            txtTotal.text = "Puntos Totales: " + PuntajeGlobal.puntaje;
    }

    private void ActualizarPuertasEnPantalla()
    {
        if (txtPuertas != null)
        {
            txtPuertas.text =
                "Puertas: " + RegistroPuertas.PuertasColocadas + "/" + puertasTotales;
        }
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
