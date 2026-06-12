using UnityEngine;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine.XR;

public class InstanciarElemento : MonoBehaviour
{
    [Header("Prefab a instanciar")]
    public GameObject prefab;

    // NUEVO: Zonas por piso
    [Header("Zonas de instancia por piso")]
    public Transform zonaPiso1;
    public Transform zonaPiso2;

    private Transform zonaActual;

    [Header("Ajustes de instancia")]
    public Vector3 offset = Vector3.up;

    [Header("Panel de error (UI)")]
    public GameObject panelError;
    public TextMeshProUGUI textoError;

    [Header("Medidor de muros (script externo)")]
    public MedidorMuros medidorMuros;

    [Header("Vigas que aparecerán al completar columnas")]
    public List<GameObject> vigasAparecer;

    [Header("Botón que aparece al completar vigas de cimentación")]
    public GameObject botonContinuar;

    [Header("Controlador XR")]
    public XRNode controlador = XRNode.LeftHand;

    private InputDevice dispositivoXR;
    private bool botonPresionadoAnterior = false;

    private List<GameObject> instancias = new List<GameObject>();
    private ZonaSnapFeedback puntajeUI;

    private static int vigasCimentacionColocadas = 0;
    private static int murosColocados = 0;
    private static int columnasColocadas = 0;
    private static int vigasAmarreColocadas = 0;

    private bool vigasYaAparecieron = false;

    private void Start()
    {
        // 🔹 Por defecto empieza en piso 1
        zonaActual = zonaPiso1;

        puntajeUI = FindObjectOfType<ZonaSnapFeedback>();

        if (panelError != null)
            panelError.SetActive(false);

        if (botonContinuar != null)
            botonContinuar.SetActive(false);
    }

    private void Update()
    {
        if (!dispositivoXR.isValid)
            dispositivoXR = InputDevices.GetDeviceAtXRNode(controlador);
        
    }

    // ===================================================
    // CAMBIO DE PISO (LLAMAR DESDE ConstruccionManager)
    // ===================================================

    public void CambiarAPiso1()
    {
        zonaActual = zonaPiso1;
        Debug.Log("Instanciando en Piso 1");
    }

    public void CambiarAPiso2()
    {
        zonaActual = zonaPiso2;
        Debug.Log("Instanciando en Piso 2");
    }

    // =========================
    // ELIMINAR ÚLTIMO
    // =========================

    public void EliminarUltimo()
    {
        if (instancias.Count > 0)
        {
            GameObject ultimo = instancias[instancias.Count - 1];
            instancias.RemoveAt(instancias.Count - 1);

            if (ultimo.CompareTag("ObjetoMuro") && medidorMuros != null)
                medidorMuros.EliminarMuro(ultimo);

            Destroy(ultimo);

            PuntajeGlobal.puntaje -= 30;
            if (PuntajeGlobal.puntaje < 0)
                PuntajeGlobal.puntaje = 0;

            if (puntajeUI != null)
                puntajeUI.SendMessage("ActualizarPuntajeEnPantalla", SendMessageOptions.DontRequireReceiver);
        }
        else
        {
            MostrarError("No hay elementos para eliminar.");
        }
    }

    // ===================================================
    // REINICIAR ESCENA
    // ===================================================

    private void ReiniciarEscena()
    {
        Debug.Log("Reiniciando construcción...");

        while (instancias.Count > 0)
        {
            EliminarUltimo();
        }

        vigasCimentacionColocadas = 0;
        murosColocados = 0;
        columnasColocadas = 0;
        vigasAmarreColocadas = 0;

        RegistroMuros.MurosColocados = 0;
        PuntajeGlobal.puntaje = 0;

        if (puntajeUI != null)
            puntajeUI.SendMessage("ActualizarPuntajeEnPantalla", SendMessageOptions.DontRequireReceiver);

        if (vigasAparecer != null)
        {
            foreach (GameObject viga in vigasAparecer)
                if (viga != null)
                    viga.SetActive(false);
        }

        vigasYaAparecieron = false;

        if (botonContinuar != null)
            botonContinuar.SetActive(false);

        Debug.Log("Construcción reiniciada correctamente.");
    }

    // ===================================================
    // INSTANCIAR
    // ===================================================

    public void Instanciar()
    {
        if (prefab == null || zonaActual == null)
        {
            MostrarError("Falta asignar el prefab o la zona de instancia.");
            return;
        }

        string tag = prefab.tag;
        Quaternion rotacion = Quaternion.identity;

        if (tag == "ObjetoViga")
            rotacion = Quaternion.Euler(0f, 0f, 90f);

        if (tag == "ObjetoViga")
        {
            vigasCimentacionColocadas++;
            InstanciarElementoReal(rotacion);

            if (botonContinuar != null && !botonContinuar.activeSelf)
                botonContinuar.SetActive(true);

            return;
        }

        if (tag == "ObjetoMuro" && prefab.name.Contains("Muro"))
        {
            if (vigasCimentacionColocadas == 0)
            {
                MostrarError("Debes colocar una viga de cimentación.");
                return;
            }

            murosColocados++;
            GameObject nuevo = InstanciarElementoReal(rotacion);

            if (medidorMuros != null)
                medidorMuros.RegistrarMuro(nuevo);

            return;
        }

        if (tag == "ObjetoColumna" && prefab.name.Contains("Columna"))
        {
            if (murosColocados == 0)
            {
                MostrarError("Debes colocar al menos un muro antes.");
                return;
            }

            if (medidorMuros != null && !medidorMuros.murosValidados)
            {
                MostrarError("Debes validar los muros antes.");
                return;
            }

            columnasColocadas++;
            InstanciarElementoReal(rotacion);

            if (columnasColocadas >= 12 && !vigasYaAparecieron)
            {
                vigasYaAparecieron = true;
                ActivarVigasAparecer();
            }

            return;
        }

        if (tag == "ObjetoVigaAmarre")
        {
            if (columnasColocadas == 0)
            {
                MostrarError("Debes colocar columnas antes.");
                return;
            }

            vigasAmarreColocadas++;
            InstanciarElementoReal(rotacion);
            return;
        }

        MostrarError("Elemento fuera de orden o desconocido.");
    }

    private void ActivarVigasAparecer()
    {
        if (vigasAparecer == null) return;

        foreach (GameObject viga in vigasAparecer)
            if (viga != null)
                viga.SetActive(true);
    }

    private GameObject InstanciarElementoReal(Quaternion rotacion)
    {
        GameObject nuevo = Instantiate(prefab, zonaActual.position + offset, rotacion);
        instancias.Add(nuevo);
        return nuevo;
    }

    private void MostrarError(string mensaje)
    {
        if (panelError != null && textoError != null)
        {
            panelError.SetActive(true);
            textoError.text = mensaje;

            CancelInvoke(nameof(OcultarPanelError));
            Invoke(nameof(OcultarPanelError), 5f);
        }
    }

    private void OcultarPanelError()
    {
        if (panelError != null)
            panelError.SetActive(false);
    }
}
