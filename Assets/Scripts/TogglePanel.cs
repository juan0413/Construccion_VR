using UnityEngine;

public class TogglePanel : MonoBehaviour
{
    [Header("Panel de elementos a mostrar/ocultar")]
    public GameObject panelElementos;

    [Header("Panel de puntaje a mostrar/ocultar")]
    public GameObject panelPuntaje;

    private bool panelActivo = false;

    // Método que puedes asignar al botón
    public void Toggle()
    {
        panelActivo = !panelActivo;

        // Activar o desactivar ambos paneles
        if (panelElementos != null) 
            panelElementos.SetActive(panelActivo);

        if (panelPuntaje != null) 
            panelPuntaje.SetActive(panelActivo);
    }
}