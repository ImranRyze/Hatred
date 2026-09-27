using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Radial "hold to interact" ring + prompt text, same singleton pattern as
/// your StaminaHUD. Assign ringFill as a UI Image with Image Type = Filled,
/// Fill Method = Radial 360.
/// </summary>
public class InteractHUD : MonoBehaviour
{
    public static InteractHUD Instance;

    [Header("References")]
    public GameObject root;
    public Image ringFill;
    public TextMeshProUGUI promptLabel;

    void Awake()
    {
        Instance = this;
        Hide();
    }

    public void ShowPrompt(string text)
    {
        if (root != null) root.SetActive(true);
        if (promptLabel != null) promptLabel.text = text;
        if (ringFill != null) ringFill.fillAmount = 0f;
    }

    public void ShowProgress(string text, float progress01)
    {
        if (root != null) root.SetActive(true);
        if (promptLabel != null) promptLabel.text = text;
        if (ringFill != null) ringFill.fillAmount = progress01;
    }

    public void Hide()
    {
        if (root != null) root.SetActive(false);
        if (ringFill != null) ringFill.fillAmount = 0f;
    }
}