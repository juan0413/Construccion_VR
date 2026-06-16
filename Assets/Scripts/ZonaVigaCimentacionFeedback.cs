using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using TMPro;

public static class RegistroVigasCimentacion
{
    public static int VigasColocadas = 0;
}

public class ZonaVigaCimentacionFeedback : MonoBehaviour
{
    [Header("Configuración de Zona")]
    public TipoElemento.Tipo tipoEsperado = TipoElemento.Tipo.ObjetoViga;
    public string nombreEsperado = "ObjetoViga";

    public Transform puntoSnap;
    public float toleranciaPosicion = 0.05f;
    public float toleranciaRotacion = 10f;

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

    [Header("UI Vigas de Cimentación")]
    public TextMeshProUGUI txtVigas;
    public int vigasTotales = 3;

    [Header("Haptic Feedback")]
    [Range(0f, 1f)]
    public float intensidadVibracion = 4.9f;

    public float duracionVibracion = 0.26f;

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

        if (tipo == null || tipo.tipo != tipoEsperado)
            return;

        if (!string.IsNullOrEmpty(nombreEsperado) &&
            !other.name.Contains(nombreEsperado))
            return;

        objetoDentro = other.gameObject;
        rend = objetoDentro.GetComponent<Renderer>();

        if (rend == null)
            return;

        float distancia = Vector3.Distance(
            objetoDentro.transform.position,
            puntoSnap.position);

        float rotacion = Quaternion.Angle(
            objetoDentro.transform.rotation,
            puntoSnap.rotation);

        if (!yaEstaCorrectamentePosicionado &&
            distancia < toleranciaPosicion &&
            rotacion < toleranciaRotacion)
        {
            yaEstaCorrectamentePosicionado = true;

            // Ajustar posición
            objetoDentro.transform.position = puntoSnap.position;

            CambiarMaterial(matVerde);

            // Vibración de ambos controladores
            VibrarControladores(
                intensidadVibracion,
                duracionVibracion);

            if (!vigaContada)
            {
                RegistroVigasCimentacion.VigasColocadas++;
                vigaContada = true;
                ActualizarVigasEnPantalla();
            }

            if (revertirCoroutine != null)
                StopCoroutine(revertirCoroutine);

            revertirCoroutine =
                StartCoroutine(RevertirMaterialDespuésDe(4f));
        }
        else if (distancia >= toleranciaPosicion ||
                 rotacion >= toleranciaRotacion)
        {
            CambiarMaterial(matAmarillo);
            yaEstaCorrectamentePosicionado = false;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var tipo = other.GetComponent<TipoElemento>();

        if (tipo == null || tipo.tipo != tipoEsperado)
            return;

        if (!string.IsNullOrEmpty(nombreEsperado) &&
            !other.name.Contains(nombreEsperado))
            return;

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
            RegistroVigasCimentacion.VigasColocadas--;
            vigaContada = false;
            ActualizarVigasEnPantalla();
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
        if (rend == null)
            return;

        if (rend.material == mat)
            return;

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
            if (sonidoVerde != null &&
                audioSource != null &&
                !puntajeVerdeSumado)
            {
                sonidoVerdeCoroutine =
                    StartCoroutine(
                        ReproducirSonidoVerdeYSumarPuntaje(2f));
            }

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
                {
                    sonidoRojoCoroutine =
                        StartCoroutine(
                            ReproducirSonidoRojoYRestarPuntaje(1f));
                }
                else
                {
                    RestarPuntos(10);

                    puntajeRojoRestado = true;
                    puntajeVerdeSumado = false;
                    puntajeAmarilloSumado = false;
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
        puntajeVerdeSumado = false;
        puntajeAmarilloSumado = false;

        sonidoRojoCoroutine = null;
    }

    private void VibrarControladores(float intensidad, float duracion)
    {
        List<InputDevice> dispositivos = new List<InputDevice>();

        InputDevices.GetDevicesWithCharacteristics(
            InputDeviceCharacteristics.HeldInHand |
            InputDeviceCharacteristics.Controller,
            dispositivos);

        foreach (InputDevice dispositivo in dispositivos)
        {
            if (dispositivo.TryGetHapticCapabilities(
                out HapticCapabilities capacidades))
            {
                if (capacidades.supportsImpulse)
                {
                    dispositivo.SendHapticImpulse(
                        0,
                        intensidad,
                        duracion);
                }
            }
        }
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

    private void ActualizarVigasEnPantalla()
    {
        if (txtVigas != null)
        {
            txtVigas.text =
                "Vigas de cimentación: " +
                RegistroVigasCimentacion.VigasColocadas +
                "/" +
                vigasTotales;
        }
    }

    private void OnGrab(SelectEnterEventArgs args)
    {
        GameObject obj =
            args.interactableObject.transform.gameObject;

        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null &&
            tipo.tipo == tipoEsperado &&
            (string.IsNullOrEmpty(nombreEsperado) ||
             obj.name.Contains(nombreEsperado)))
        {
            Renderer r = obj.GetComponent<Renderer>();

            if (r != null)
                r.material = matRojo;
        }
    }

    private void OnRelease(SelectExitEventArgs args)
    {
        GameObject obj =
            args.interactableObject.transform.gameObject;

        var tipo = obj.GetComponent<TipoElemento>();

        if (tipo != null &&
            tipo.tipo == tipoEsperado &&
            (string.IsNullOrEmpty(nombreEsperado) ||
             obj.name.Contains(nombreEsperado)) &&
            objetoDentro != obj)
        {
            Renderer r = obj.GetComponent<Renderer>();

            if (r != null)
                r.material = matOriginal;
        }
    }
}