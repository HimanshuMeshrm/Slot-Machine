
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SoundToggleController : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private Button soundButton;
    [SerializeField] private TMP_Text soundButtonText;

    private bool isMuted;

    private const string SoundKey = "SoundMuted";

    private void Awake()
    {
        isMuted = PlayerPrefs.GetInt(SoundKey, 0) == 1;

        ApplySoundSettings();
    }

    private void OnEnable()
    {
        soundButton.onClick.AddListener(ToggleSound);
    }

    private void OnDisable()
    {
        soundButton.onClick.RemoveListener(ToggleSound);
    }

    private void ToggleSound()
    {
        isMuted = !isMuted;

        ApplySoundSettings();

        // Save the player's audio preference.
        PlayerPrefs.SetInt(SoundKey, isMuted ? 1 : 0);
        PlayerPrefs.Save();
    }

    private void ApplySoundSettings()
    {
        AudioListener.volume = isMuted ? 0f : 1f;

        soundButtonText.text =
            isMuted ? "SOUND: OFF" : "SOUND: ON";
    }
}
