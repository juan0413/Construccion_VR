using UnityEngine;

public class TipoElemento : MonoBehaviour
{
    public enum Tipo
    {
        ObjetoColumna,
        ObjetoMuro,
        ObjetoViga,
        ObjetoPuerta,
        ObjetoVigaAmarre,
        ObjetoVentana,
        ObjetoCubierta
        
    }

    
    public Tipo tipo;
}