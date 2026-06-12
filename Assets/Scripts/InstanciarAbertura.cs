using UnityEngine;

public class InstanciarAbertura : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject prefabVentana;
    public GameObject prefabPuerta;

    [Header("Zona de instancia")]
    public Transform puntoInstancia;

    [Header("Ajustes")]
    public Vector3 offset;

    public void InstanciarVentana()
    {
        Instanciar(prefabVentana);
    }

    public void InstanciarPuerta()
    {
        Instanciar(prefabPuerta);
    }

    private void Instanciar(GameObject prefab)
    {
        Vector3 posicion = puntoInstancia.position + offset;
        Quaternion rotacion = puntoInstancia.rotation;

        Instantiate(prefab, posicion, rotacion);
    }
}