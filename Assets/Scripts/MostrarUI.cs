using UnityEngine;
using UnityEngine.UI;

public class MostrarUI : MonoBehaviour
{
    public GameObject botonMostrarUI;
    public GameObject panelUI;

    void Start()
    {
        // Ocultar ambos al principio
        botonMostrarUI.SetActive(false);
        panelUI.SetActive(false);

        // Mostrar el botón luego de 8 segundos
        Invoke(nameof(MostrarBoton), 8f);
    }

    void MostrarBoton()
    {
        botonMostrarUI.SetActive(true);
    }

    // Este método lo llamará el botón
    public void MostrarPanel()
    {
        panelUI.SetActive(true);
        botonMostrarUI.SetActive(false); // Opcional: esconder botón después
    }
}