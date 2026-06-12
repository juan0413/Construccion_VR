using UnityEngine;
using UnityEngine.SceneManagement;

public class CambiarScene1 : MonoBehaviour
{
    public GameObject panelPrincipal;       // Panel inicial
    public GameObject panelInstrucciones;   // Panel de instrucciones
    public string nombreEscena = "Tipo_sistema";

    // Método para ocultar el panel principal y mostrar el de instrucciones
    public void MostrarInstrucciones()
    {
        panelPrincipal.SetActive(false);
        panelInstrucciones.SetActive(true);
    }

    // Método que se ejecuta al presionar el botón "Continuar"
    public void Continuar()
    {
        SceneManager.LoadScene(nombreEscena);
    }
}
