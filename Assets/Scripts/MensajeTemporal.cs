using UnityEngine;

public class MensajeTemporal : MonoBehaviour
{
    public GameObject mensajeUI;
    public float duracion = 10f;

    void Start()
    {
        MostrarMensaje();
    }

    public void MostrarMensaje()
    {
        if (mensajeUI != null)
        {
            mensajeUI.SetActive(true);
            CancelInvoke(); // por si se vuelve a llamar
            Invoke("OcultarMensaje", duracion);
        }
    }

    void OcultarMensaje()
    {
        if (mensajeUI != null)
        {
            mensajeUI.SetActive(false);
        }
    }
}