using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InGameMenuPanel : MonoBehaviour
{
    public Toggle musicToggle, sfxToggle;
    public TMP_Text musicLabel, sfxLabel;

    void OnEnable()
    {
        var a = AudioManager.Instance;
        if (a == null) return;
        musicToggle.SetIsOnWithoutNotify(a.MusicOn);
        sfxToggle.SetIsOnWithoutNotify(a.SfxOn);
        Refresh();
    }

    public void OnMusicChanged(bool on)
    {
        AudioManager.Instance.SetMusic(on);
        Refresh();
    }

    public void OnSfxChanged(bool on)
    {
        AudioManager.Instance.SetSfx(on);
        Refresh();
    }

    void Refresh()
    {
        musicLabel.text = "Music: " + (musicToggle.isOn ? "ON" : "OFF");
        sfxLabel.text = "Sound: " + (sfxToggle.isOn ? "ON" : "OFF");
    }
}