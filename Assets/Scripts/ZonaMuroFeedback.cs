using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public static class RegistroMuros
{
    public static int MurosColocados = 0; // Contador global
}

public class ZonaMuroFeedback : MonoBehaviour
{
    [Header("Configuración de Zona")]
    public TipoElemento.Tipo tipoEsperado = TipoElemento.Tipo.ObjetoMuro;
    public string nombreEsperado = "ObjetoMuro";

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

    [Header("UI Muros")]
    public TextMeshProUGUI txtMuros;
    public int murosTotales = 5;

    private Renderer rend;
    private GameObject objetoDentro;
    private Coroutine revertirCoroutine;
    private Coroutine sonidoVerdeCoroutine;
    private Coroutine sonidoRojoCoroutine;

    private bool yaEstaCorrectamentePosicionado = false;
    private bool puntajeVerdeSumado = false;
    private bool puntajeAmarilloSumado = false;
    private bool puntajeRojoRestado = false;

    private bool muroContado = false; // Evita doble conteo mientras está dentro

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
        ActualizarMurosEnPantalla();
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

            if (!muroContado)
            {
                RegistroMuros.MurosColocados++;
                muroContado = true;
                ActualizarMurosEnPantalla();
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

        if (muroContado)
        {
            RegistroMuros.MurosColocados--;
            muroContado = false;
            ActualizarMurosEnPantalla();
        }
    }

    private IEnumerator RevertirMaterialDespuésDe(float segundos)
    {
        yield return new WaitForSeconds(segundos);

        if (rend != null)
            CambiarMaterial(matOriginal);

        puntajeVerdeSumado = false;
        puntajeAmarilloSumado = false;
        puntajeRojoRestado = false;
    }

    private void CambiarMaterial(Material mat)
    {
        if (rend == null) return;
        if (rend.material == mat) return;

        if (sonidoVerdeCoroutine != null)
        {
            StopCoroutine(sonidoVerdeCoroutine);
            sonidoVerdeCoroutine = null;
        }

        if (sonidoRojoCoroutine != null)
        {
            StopCoroutine(sonidoRojoCoroutine);
            sonidoRojoCoroutine = null;
        }

        rend.material = mat;

        if (mat == matVerde)
        {
            if (sonidoVerde != null && audioSource != null && !puntajeVerdeSumado)
                sonidoVerdeCoroutine = StartCoroutine(ReproducirSonidoVerdeYSumarPuntaje(2f));

            puntajeAmarilloSumado = false;
            puntajeRojoRestado = false;
        }
        else if (mat == matAmarillo)
        {
            if (!puntajeAmarilloSumado)
            {
                SumarPuntos(2);
                puntajeAmarilloSumado = true;
                puntajeVerdeSumado = false;
                puntajeRojoRestado = false;
            }
        }
        else if (mat == matRojo)
        {
            if (!puntajeRojoRestado)
            {
                if (sonidoRojo != null && audioSource != null)
                    sonidoRojoCoroutine = StartCoroutine(ReproducirSonidoRojoYRestarPuntaje(1f));
                else
                {
                    RestarPuntos(10);
                    puntajeRojoRestado = true;
                }
            }
        }
        else
        {
            puntajeVerdeSumado = false;
            puntajeAmarilloSumado = false;
            puntajeRojoRestado = false;
        }
    }

    private IEnumerator ReproducirSonidoVerdeYSumarPuntaje(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && sonidoVerde != null)
            audioSource.PlayOneShot(sonidoVerde);

        SumarPuntos(10);
        puntajeVerdeSumado = true;
        sonidoVerdeCoroutine = null;
    }

    private IEnumerator ReproducirSonidoRojoYRestarPuntaje(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (audioSource != null && sonidoRojo != null)
            audioSource.PlayOneShot(sonidoRojo);

        RestarPuntos(10);
        puntajeRojoRestado = true;
        sonidoRojoCoroutine = null;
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

        if (textoPuntaje != null && txtTotal == null)
            textoPuntaje.text = "Puntos Totales: " + PuntajeGlobal.puntaje;
    }

    private void ActualizarMurosEnPantalla()
    {
        if (txtMuros != null)
            txtMuros.text = "Muros: " + RegistroMuros.MurosColocados + "/" + murosTotales;
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        GameObject obj = args.interactableObject.transform.gameObject;
        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null && tipo.tipo == tipoEsperado &&
            (string.IsNullOrEmpty(nombreEsperado) || obj.name.Contains(nombreEsperado)))
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.material = matRojo;
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        GameObject obj = args.interactableObject.transform.gameObject;
        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null && tipo.tipo == tipoEsperado &&
            (string.IsNullOrEmpty(nombreEsperado) || obj.name.Contains(nombreEsperado)) &&
            objetoDentro != obj)
        {
            Renderer r = obj.GetComponent<Renderer>();
            if (r != null) r.material = matOriginal;
        }
    }
}
