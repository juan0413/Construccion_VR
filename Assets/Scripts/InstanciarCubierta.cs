using UnityEngine;

public class InstanciarCubierta : MonoBehaviour
{
    [Header("Prefab de la cubierta")]
    public GameObject prefabCubierta;

    [Header("Zona de instanciación")]
    public Transform puntoInstancia;

    [Header("Ajustes")]
    public Vector3 offset;

    private bool cubiertaInstanciada = false;

    public void ColocarCubierta()
    {
        if (cubiertaInstanciada) return;

        Vector3 posicion = puntoInstancia.position + offset;
        Quaternion rotacion = puntoInstancia.rotation;

        Instantiate(prefabCubierta, posicion, rotacion);

        cubiertaInstanciada = true;

        Debug.Log("✔ Cubierta instanciada automáticamente");
    }
}