using UnityEngine;

public class BrilloPulsante : MonoBehaviour
{
    private Renderer[] renderers;          // ✅ Todos los Mesh Renderer hijos
    public Color colorEmision = Color.cyan;
    public float intensidadMin = 0f;
    public float intensidadMax = 3f;
    public float velocidad = 1.5f;

    private void Start()
    {
        // ✅ Obtiene todos los Mesh Renderer en este objeto y en sus hijos
        renderers = GetComponentsInChildren<Renderer>();

        // ✅ Activar la emisión en todos los materiales
        foreach (var r in renderers)
        {
            if (r.material.HasProperty("_EmissionColor"))
                r.material.EnableKeyword("_EMISSION");
        }
    }

    private void Update()
    {
        // ✅ Animar la intensidad de la emisión con efecto pulso
        float intensidad = Mathf.PingPong(Time.time * velocidad, intensidadMax - intensidadMin) + intensidadMin;

        foreach (var r in renderers)
        {
            if (r.material.HasProperty("_EmissionColor"))
                r.material.SetColor("_EmissionColor", colorEmision * intensidad);
        }
    }
}