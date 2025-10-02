using UnityEngine;
using UnityEngine.UI;

public class TrackInputManager : MonoBehaviour
{
    [Header("Слайдеры")]
    public Slider slider1;
    public Slider slider2;

    [Header("Выходные значения для слайдера 1")]
    [Range(-1f, 1f)] public float slider1Positive; // >0.5 → 0..1
    [Range(-1f, 1f)] public float slider1Negative; // <0.5 → 0..-1

    [Header("Выходные значения для слайдера 2")]
    [Range(-1f, 1f)] public float slider2Positive; // >0.5 → 0..1
    [Range(-1f, 1f)] public float slider2Negative; // <0.5 → 0..-1

    void Update()
    {
        // Первый слайдер
        if (slider1.value > 0.5f)
        {
            float t = (slider1.value - 0.5f) / 0.5f; // 0..1
            slider1Positive = t;
            slider1Negative = 0f;
        }
        else if (slider1.value < 0.5f)
        {
            float t = (slider1.value - 0.5f) / 0.5f; // -1..0
            slider1Negative = t;
            slider1Positive = 0f;
        }
        else
        {
            slider1Positive = 0f;
            slider1Negative = 0f;
        }

        // Второй слайдер
        if (slider2.value > 0.5f)
        {
            float t = (slider2.value - 0.5f) / 0.5f; // 0..1
            slider2Positive = t;
            slider2Negative = 0f;
        }
        else if (slider2.value < 0.5f)
        {
            float t = (slider2.value - 0.5f) / 0.5f; // -1..0
            slider2Negative = t;
            slider2Positive = 0f;
        }
        else
        {
            slider2Positive = 0f;
            slider2Negative = 0f;
        }
        
    }


}