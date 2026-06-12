using UnityEngine;

public class AudioControl : MonoBehaviour
{
    public AudioSource audioHabla;
    public Animator animador;
    public Transform jugador;
    public float distanciaActivacion = 2.0f;

    private bool haHablado = false;

    void Start()
    {
        if (animador != null)
        {
            animador.SetBool("IsTalking", false);
        }
    }

    void Update()
    {
        if (haHablado) return;

        float distancia = Vector3.Distance(jugador.position, transform.position);

        if (distancia < distanciaActivacion)
        {
            IniciarDialogo();
        }
    }

    void IniciarDialogo()
    {
        haHablado = true;

        // 1. Activar animación de hablar
        if (animador != null)
        {
            animador.SetBool("IsTalking", true);
        }

        // 2. Reproducir el audio
        if (audioHabla != null)
        {
            // Para asegurar que se escuche desde el principio
            audioHabla.Stop();
            audioHabla.Play();
        }

        // 3. Finalizar después del tiempo del audio
        Invoke(nameof(FinalizarDialogo), audioHabla.clip.length);
    }

    void FinalizarDialogo()
    {
        if (animador != null)
        {
            animador.SetBool("IsTalking", false);
        }
    }
}