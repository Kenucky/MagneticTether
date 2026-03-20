using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GunModeUI : MonoBehaviour
{
    [Header("References")]
    public TetherGun tetherGun;

    [Header("Mode Label")]
    public TextMeshProUGUI modeLabel;

    [Header("Mode Icon — the colored circle/square")]
    public Image modeIcon;

    [Header("Background panel behind the whole widget")]
    public Image backgroundPanel;

    [Header("Colors for Magnetic mode")]
    public Color magneticLabelColor   = new Color(1f,   0.85f, 0.1f,  1f);
    public Color magneticIconColor    = new Color(1f,   0.75f, 0f,    1f);
    public Color magneticPanelColor   = new Color(0.15f,0.12f, 0f,    0.7f);

    [Header("Colors for Elastic mode")]
    public Color elasticLabelColor    = new Color(0.2f, 0.9f,  1f,    1f);
    public Color elasticIconColor     = new Color(0f,   0.75f, 1f,    1f);
    public Color elasticPanelColor    = new Color(0f,   0.1f,  0.2f,  0.7f);

    void OnEnable()
    {
        if (tetherGun != null)
            tetherGun.OnModeChanged += UpdateUI;
    }

    void OnDisable()
    {
        if (tetherGun != null)
            tetherGun.OnModeChanged -= UpdateUI;
    }

    void Start()
    {
        // Set the correct state immediately when the scene loads
        if (tetherGun != null)
            UpdateUI(tetherGun.CurrentMode);
    }

    void UpdateUI(GunMode mode)
    {
        bool isMagnetic = mode == GunMode.Magnetic;

        if (modeLabel != null)
        {
            modeLabel.text  = isMagnetic ? "MAGNETIC" : "ELASTIC";
            modeLabel.color = isMagnetic ? magneticLabelColor : elasticLabelColor;
        }

        if (modeIcon != null)
            modeIcon.color = isMagnetic ? magneticIconColor : elasticIconColor;

        if (backgroundPanel != null)
            backgroundPanel.color = isMagnetic ? magneticPanelColor : elasticPanelColor;
    }
}