using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlanoSelector : MonoBehaviour
{
    [Header("Prefabs de Planos")]
    public GameObject planoCuadradoPrefab;
    public GameObject planoRectangularPrefab;
    public GameObject planoLPrefab;

    [Header("Referencias en Escena")]
    public Transform planoPrincipalTransform;
    private GameObject planoActual;

    [Header("UI Principal")]
    public GameObject uiPanel;

    private GameObject planoSeleccionado;

    [Header("UI de Altura")]
    public GameObject panelAltura; 
    public Button botonAlturaCorrecta; 
    public Button botonAlturaIncorrecta1;
    public Button botonAlturaIncorrecta2;

    [Header("Mensajes")]
    public GameObject mensajePanel;
    public TMP_Text mensajeTexto;
    public float duracionMensaje = 4f;

    [Header("Checklist Panel")]
    public GameObject panelChecklist;
    public TMP_Text textoChecklist;
    public Image chuloTerreno;

    // Variables internas
    private string terrenoSeleccionado = "";
    private string alturaSeleccionada = "";
    private string escenaDestino = "";

    void Start()
    {
        if (panelChecklist != null)
            panelChecklist.SetActive(false);

        if (chuloTerreno != null)
            chuloTerreno.gameObject.SetActive(false);

        if (panelAltura != null)
            panelAltura.SetActive(false);
    }

    // Método para plano cuadrado
    public void SeleccionarPlanoCuadrado()
    {
        planoSeleccionado = planoCuadradoPrefab;
        terrenoSeleccionado = "Terreno Cuadrado";
        alturaSeleccionada = "2.40 m";
        escenaDestino = "TerrenoCuadradoMC";

        ConfirmarInstancia();

        // Cerrar panel anterior
        CerrarUI();

        // Mostrar interfaz de altura
        if (panelAltura != null)
            panelAltura.SetActive(true);

        //  Asignar eventos a los botones
        botonAlturaCorrecta.onClick.RemoveAllListeners();
        botonAlturaIncorrecta1.onClick.RemoveAllListeners();
        botonAlturaIncorrecta2.onClick.RemoveAllListeners();

        botonAlturaCorrecta.onClick.AddListener(AlturaCorrecta);
        botonAlturaIncorrecta1.onClick.AddListener(AlturaIncorrecta);
        botonAlturaIncorrecta2.onClick.AddListener(AlturaIncorrecta);
    }

    public void SeleccionarPlanoRectangular()
    {
        planoSeleccionado = planoRectangularPrefab;
        terrenoSeleccionado = "Terreno Rectangular";
        alturaSeleccionada = "3.80 m";
        escenaDestino = "TerrenoRectangular";
        ConfirmarInstancia();
    }

    public void SeleccionarPlanoL()
    {
        planoSeleccionado = planoLPrefab;
        terrenoSeleccionado = "Terreno en L";
        alturaSeleccionada = "4.60 m";
        escenaDestino = "TerrenoL";
        ConfirmarInstancia();
    }

    private void ConfirmarInstancia()
    {
        if (planoSeleccionado != null)
        {
            if (planoActual != null)
                Destroy(planoActual);

            planoActual = Instantiate(planoSeleccionado, planoPrincipalTransform.position, Quaternion.identity);

            MostrarMensaje("Has seleccionado el " + terrenoSeleccionado);

            // Guardar selección
            PlayerPrefs.SetString("TerrenoSeleccionado", terrenoSeleccionado);
            PlayerPrefs.SetString("AlturaSeleccionada", alturaSeleccionada);
            PlayerPrefs.Save();
        }
    }

    // 🔹 Métodos de altura
    private void AlturaCorrecta()
    {
        PlayerPrefs.SetString("AlturaSeleccionada", "2.40 m");
        PlayerPrefs.Save();

        if (panelAltura != null)
            panelAltura.SetActive(false);

        // Actualizar checklist cuando se elige la altura correcta
        if (chuloTerreno != null)
            chuloTerreno.gameObject.SetActive(true);

        ActualizarChecklist();

        // Mostrar mensaje y cargar escena con retraso
        MostrarMensaje(" Altura entre piso correcta. Cargando actividad 2...");
        StartCoroutine(CargarEscenaConRetraso(4f)); 
    }

    private void AlturaIncorrecta()
    {
        MostrarMensaje("Altura entre piso incorrecta");
    }

    private void ActualizarChecklist()
    {
        if (panelChecklist != null && textoChecklist != null)
        {
            panelChecklist.SetActive(true);
            textoChecklist.text =
                "Tipo de terreno: " + terrenoSeleccionado + "\n" +
                "Altura definida: " + alturaSeleccionada;
        }
    }

    private IEnumerator CargarEscenaConRetraso(float segundos)
    {
        yield return new WaitForSeconds(segundos);

        if (!string.IsNullOrEmpty(escenaDestino))
        {
            SceneManager.LoadScene(escenaDestino);
        }
    }

    // Método para cerrar paneles anteriores
    public void CerrarUI()
    {
        if (uiPanel != null)
            uiPanel.SetActive(false);
    }

    void MostrarMensaje(string mensajePrincipal, float tiempoEntreMensajes = 3f)
    {
        if (mensajePanel != null && mensajeTexto != null)
        {
            StopAllCoroutines();
            StartCoroutine(MostrarMensajesYBoton(mensajePrincipal, tiempoEntreMensajes));
        }
    }

    IEnumerator MostrarMensajesYBoton(string mensaje1, float espera)
    {
        mensajeTexto.text = mensaje1;
        mensajePanel.SetActive(true);
        yield return new WaitForSeconds(duracionMensaje);
        mensajePanel.SetActive(false);
    }
}
