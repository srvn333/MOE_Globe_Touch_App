using UnityEngine;

public class HomeButtonController : MonoBehaviour
{
    public int triggerIndex;
    private OSCSender oscSender;

    void Start()
    {
        oscSender = FindObjectOfType<OSCSender>();
    }

    public void OnClick()
    {
        UIButtonController.DeselectActiveButton();
        oscSender.SendTrigger(triggerIndex);
    }
}
