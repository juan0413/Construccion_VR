using UnityEngine; 
using UnityEngine.SceneManagement; 

 

public class CambiarScene2 : MonoBehaviour 

{ 

    public string nombreEscena; 

 

    public void CargarEscena() 

    { 

        SceneManager.LoadScene("Actividad1_PracticaMC"); 

    } 

} 
