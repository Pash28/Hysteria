using UnityEngine;
using UnityEngine.UI;

public class VolumeController : MonoBehaviour
{
    public AudioSource audioSource; // Ссылка на источник звука
    private Slider slider;

    void Start()
    {
        slider = GetComponent<Slider>();
        slider.value = audioSource.volume; // Установка начального значения
        slider.onValueChanged.AddListener(SetVolume);
    }

    public void SetVolume(float value)
    {
        audioSource.volume = value; // Изменение громкости
    }
}
