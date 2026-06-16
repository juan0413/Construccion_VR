using UnityEngine;                  // Librería principal de Unity para manejo de objetos, escenas y componentes.
using System.Collections.Generic;   // Permite el uso de estructuras de datos dinámicas como List.
using TMPro;                        // Librería para manejo de textos avanzados en interfaz (TextMeshPro).

// Clase que gestiona el cálculo y validación de la longitud total de los muros en la vivienda.
public class MedidorMuros : MonoBehaviour
{
    [Header("UI de longitud total")]
    public TextMeshProUGUI textoLongitud; 
    // Texto en pantalla que muestra la longitud acumulada de los muros construidos.

    [Header("Panel de verificación")]
    public GameObject panelResultado; 
    // Panel visual que informa si la configuración estructural es correcta o incorrecta.

    public TextMeshProUGUI textoPanelResultado; 
    // Texto interno del panel que comunica el resultado de la verificación.

    private List<GameObject> muros = new List<GameObject>(); 
    // Lista que almacena todos los muros registrados en la escena.

    private float longitudTotal = 0f; 
    // Variable acumuladora de la longitud total de muros en metros.

    private const float META_LONGITUD = 19.25f; 
    // Valor objetivo de longitud mínima requerida según el criterio del ejercicio estructural.

    // Estado lógico que indica si la configuración ya fue validada correctamente.
    public bool murosValidados = false;

    private void Start()
    {
        // Al iniciar la escena, el panel de resultado permanece oculto.
        if (panelResultado != null)
            panelResultado.SetActive(false);
    }

    // Método que registra un nuevo muro en el sistema de medición.
    public void RegistrarMuro(GameObject muro)
    {
        if (muro == null) return; 
        // Verificación para evitar errores por referencias nulas.

        muros.Add(muro); 
        // Se almacena el muro en la lista de control.

        float largo = muro.transform.localScale.z; 
        // Se obtiene la longitud del muro considerando su escala en el eje Z.

        longitudTotal += largo; 
        // Se acumula la longitud del muro al total general.

        ActualizarUI(); 
        // Se actualiza la interfaz gráfica con el nuevo valor calculado.

        murosValidados = false; 
        // Toda modificación invalida la verificación previa.
    }

    // Método que elimina un muro del sistema de medición.
    public void EliminarMuro(GameObject muro)
    {
        if (muro == null) return; 
        // Validación de referencia.

        if (muros.Contains(muro))
        {
            float largo = muro.transform.localScale.z; 
            // Se obtiene la longitud del muro a eliminar.

            longitudTotal -= largo; 
            // Se descuenta su aporte del total acumulado.

            muros.Remove(muro); 
            // Se elimina el muro de la lista de control.

            ActualizarUI(); 
            // Se actualiza la visualización del nuevo total.

            murosValidados = false; 
            // La modificación invalida la validación estructural previa.
        }
    }

    // Método encargado de actualizar el texto en pantalla.
    private void ActualizarUI()
    {
        if (textoLongitud != null)
            textoLongitud.text = $"Longitud total de muros: {longitudTotal:F2} m";
        // Se muestra la longitud con dos decimales, manteniendo precisión métrica.
    }

    // Método que evalúa si la longitud total cumple el criterio estructural establecido. 
    public void VerificarMuros()
    {
        if (panelResultado == null || textoPanelResultado == null) return; 
        // Validación de componentes de interfaz.

        panelResultado.SetActive(true); 
        // Se activa el panel de resultado para mostrar la evaluación.

        // Se verifica si la longitud alcanza o supera la meta establecida.
        if (Mathf.Approximately(longitudTotal, META_LONGITUD) || longitudTotal >= META_LONGITUD)
        {
            textoPanelResultado.text = "Felicitaciones la formula para longitud de muros es: 1 (Números de pisos) * 0,25 (Coeficiente de Cali) * 12 m x 12 m (Dimensión del terreno) / 20";
            textoPanelResultado.color = Color.green; 
            // Indicador visual positivo asociado a cumplimiento estructural.

            murosValidados = true; 
            // Se confirma validación exitosa.
        }
        else
        {
            textoPanelResultado.text = "Intenta de nuevo, la formula para longitud de muros es: 1 (Números de pisos) * 0,25 (Coeficiente de Cali) * 12 m x 12 m (Dimensión del terreno) / 20";
            textoPanelResultado.color = Color.red; 
            // Indicador visual negativo asociado a incumplimiento.

            murosValidados = false; 
            // Se mantiene estado no validado.
        }

        CancelInvoke(nameof(OcultarPanelResultado)); 
        // Evita ejecuciones múltiples del temporizador.

        Invoke(nameof(OcultarPanelResultado), 10f); 
        // El panel se oculta automáticamente después de 10 segundos.
    }

    // Método que desactiva el panel de resultado.
    private void OcultarPanelResultado()
    {
        if (panelResultado != null)
            panelResultado.SetActive(false);
        // Se oculta el panel para mantener limpia la interfaz.
    }
}