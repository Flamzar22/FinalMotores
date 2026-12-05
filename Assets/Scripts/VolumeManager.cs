using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{
    [SerializeField] private AudioMixer audioMixer;
    [SerializeField] private Slider slider;
    [SerializeField] private string volumeParameter;

    private void Start()
    {
        slider.minValue = 0.0001f;
        slider.maxValue = 1f;
        slider.value = PlayerPrefs.GetFloat(volumeParameter, 0.5f);

        SetVolume(slider.value);
        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float volume)
    {
        float decibeles = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;
        audioMixer.SetFloat(volumeParameter, decibeles);
        PlayerPrefs.SetFloat(volumeParameter, volume);
    }
}
