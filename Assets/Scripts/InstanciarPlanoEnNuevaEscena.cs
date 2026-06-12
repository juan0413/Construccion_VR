using UnityEngine;

public class InstanciarPlanoEnNuevaEscena : MonoBehaviour
{
    public GameObject planoCuadradoPrefab;
    public GameObject planoRectangularPrefab;
    public GameObject planoLPrefab;

    public GameObject vigaCimentacionPrefab; // Aquí asignas el prefab de la viga
    public Transform zonaDeConstruccion;

    void Start()
    {
        int indexPlano = PlayerPrefs.GetInt("PlanoSeleccionadoIndex", -1);
        Debug.Log("Índice seleccionado desde PlayerPrefs: " + indexPlano);

        GameObject plano = null;

        switch (indexPlano)
        {
            case 0: plano = planoCuadradoPrefab; break;
            case 1: plano = planoRectangularPrefab; break;
            case 2: plano = planoLPrefab; break;
            default:
                Debug.LogWarning("Índice de plano no válido: " + indexPlano);
                return;
        }

        if (zonaDeConstruccion == null)
        {
            Debug.LogError("Falta asignar 'zonaDeConstruccion' en el inspector.");
            return;
        }

        if (plano == null)
        {
            Debug.LogError("El prefab del plano no fue asignado correctamente.");
            return;
        }

        // Instanciar el plano
        GameObject planoInstanciado = Instantiate(plano, zonaDeConstruccion.position, Quaternion.identity);

        // Si es el plano cuadrado, colocar vigas en los bordes
        if (indexPlano == 0 && vigaCimentacionPrefab != null)
        {
            float offsetLateral = 6.4f; // mitad del lado del terreno
            float altura = 0.94f;       // altura a la que estarán las vigas

            Vector3 centro = planoInstanciado.transform.position;

            // Posiciones y rotaciones para las vigas en cada lado
            Vector3[] posicionesVigas = new Vector3[]
            {
                centro + new Vector3(0, altura,  offsetLateral), // lado superior
                centro + new Vector3(0, altura, -offsetLateral), // lado inferior
                centro + new Vector3(-offsetLateral, altura, 0), // lado izquierdo
                centro + new Vector3( offsetLateral, altura, 0), // lado derecho
            };

            Quaternion[] rotacionesVigas = new Quaternion[]
            {
                Quaternion.identity,                           // horizontal (lado superior)
                Quaternion.identity,                           // horizontal (lado inferior)
                Quaternion.Euler(0, 90f, 0),                   // vertical (lado izquierdo)
                Quaternion.Euler(0, 90f, 0),                   // vertical (lado derecho)
            };

            for (int i = 0; i < posicionesVigas.Length; i++)
            {
                Instantiate(vigaCimentacionPrefab, posicionesVigas[i], rotacionesVigas[i]);
            }
        }
        else if (vigaCimentacionPrefab == null)
        {
            Debug.LogWarning("Falta asignar 'vigaCimentacionPrefab' en el inspector.");
        }
    }
}
