using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.XR;

public class PauseMenuVR : MonoBehaviour
{
    public GameObject pauseMenu;

    private bool isPaused = false;
    private InputDevice leftController;

    void Start()
    {
        pauseMenu.SetActive(false);

        var devices = new System.Collections.Generic.List<InputDevice>();
        InputDevices.GetDevicesAtXRNode(XRNode.LeftHand, devices);

        if (devices.Count > 0)
        {
            leftController = devices[0];
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
    	{
        	TogglePause();
    	}
    }

    public void TogglePause()
    {
        isPaused = !isPaused;

        pauseMenu.SetActive(isPaused);

        if (isPaused)
            Time.timeScale = 0f;
        else
            Time.timeScale = 1f;
    }

    public void RegresarMenuPrincipal()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu_principal");
    }

    public void SalirAplicacion()
    {
        Application.Quit();
    }
}