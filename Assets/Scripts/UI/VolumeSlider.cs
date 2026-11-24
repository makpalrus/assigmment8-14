using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeSlider : MonoBehaviour
{
    public AudioMixer mixer;
    public Slider slider;
    public string param = "MusicVol";

    void OnEnable()
    {
        SaveData data = SaveManager.Instance.Data;
        float value = data.soundVolume;
        if (param == "MasterVol") value = data.masterVolume;
        else if (param == "MusicVol") value = data.musicVolume;
        slider.SetValueWithoutNotify(value);
    }

    public void Set(float value)
    {
        float decibels = Mathf.Log10(Mathf.Max(value, .0001f)) * 20f;
        mixer.SetFloat(param, decibels);
        SaveData data = SaveManager.Instance.Data;
        if (param == "MasterVol") data.masterVolume = value;
        else if (param == "MusicVol") data.musicVolume = value;
        else
        {
            data.soundVolume = value;
            mixer.SetFloat("UIVol", decibels);
        }
        SaveManager.Instance.Save();
    }
}
