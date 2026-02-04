using UnityEngine;
using UnityEngine.UI;

public class UIButtonController : MonoBehaviour
{
    public int triggerIndex;

    [Header("Background (Image)")]
    public Image backgroundImage;

    [Header("Text (RawImage)")]
    public RawImage textImage;

    [Header("Sprites / Textures")]
    public Sprite bgNormal;
    public Sprite bgSelected;

    public Texture textNormal;
    public Texture textSelected;

    private static UIButtonController activeButton;
    private OSCSender oscSender;

    private Color originalBgColor;

    void Start()
    {
        oscSender = FindObjectOfType<OSCSender>();
        originalBgColor = backgroundImage.color;
        ResetVisual();
    }

    public void OnClick()
    {
        if (activeButton != null)
            activeButton.ResetVisual();

        SetSelected();
        activeButton = this;

        oscSender.SendTrigger(triggerIndex);
    }

    public static void DeselectActiveButton()
    {
        if (activeButton != null)
        {
            activeButton.ResetVisual();
            activeButton = null;
        }
    }

    void SetSelected()
    {
        float a = backgroundImage.color.a;
        backgroundImage.sprite = bgSelected;
        backgroundImage.color = new Color(1f, 1f, 1f, a);
        textImage.texture = textSelected;
    }

    void ResetVisual()
    {
        backgroundImage.sprite = bgNormal;
        backgroundImage.color = originalBgColor;
        textImage.texture = textNormal;
    }
}
