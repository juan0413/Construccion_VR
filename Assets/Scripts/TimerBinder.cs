using UnityEngine;
using TMPro;

public class TimerBinder : MonoBehaviour
{
    public TextMeshProUGUI sceneTimerText;

    void Start()
    {
        if (VRGameTimer.Instance != null)
        {
            VRGameTimer.Instance.SetTimerText(sceneTimerText);
        }
    }
}