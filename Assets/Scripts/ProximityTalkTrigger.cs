using UnityEngine;
using TMPro;
using System.Collections;

public class ProximityTalkTrigger : MonoBehaviour
{
    public Animator animador;
    public Transform jugador;
    public float distanciaActivacion = 2.0f;

    public AudioSource audioHabla;
    public TextMeshProUGUI subtituloTMP;
    public string textoSubtitulo = "Recuerda que la charla de seguridad es un espacio importante...";

    private bool yaHablo = false;

    void Update()
    {
        if (yaHablo) return;

        float distancia = Vector3.Distance(jugador.position, transform.position);

        if (distancia < distanciaActivacion)
        {
            yaHablo = true;
            IniciarCharla();
        }
    }

    void IniciarCharla()
    {
        animador.SetBool("IsTalking", true);

        if (audioHabla != null)
            audioHabla.Play();

        if (subtituloTMP != null)
        {
            subtituloTMP.text = textoSubtitulo;
            subtituloTMP.gameObject.SetActive(true);
        }

        StartCoroutine(FinalizarCharla());
    }

    IEnumerator FinalizarCharla()
    {
        float duracion = audioHabla != null ? audioHabla.clip.length : 5f;
        yield return new WaitForSeconds(duracion);

        animador.SetBool("IsTalking", false);

        if (subtituloTMP != null)
        {
            subtituloTMP.gameObject.SetActive(false);
        }
    }
}
