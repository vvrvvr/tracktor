using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class TrackSliderControl : MonoBehaviour, IPointerUpHandler
{
    [Header("References")]
    public Slider slider1;
    public Slider slider2;

    [Header("Settings")]
    [Range(0f, 0.5f)]
    public float deadZone = 0.05f; // зона вокруг 0.5
    public float returnSpeed = 1f; // скорость возврата

    private bool slider1Returning;
    private bool slider2Returning;

    void Start()
    {
        // Ставим оба слайдера в середину
        if (slider1 != null) slider1.value = 0.5f;
        if (slider2 != null) slider2.value = 0.5f;
    }

    void Update()
    {
        // Плавный возврат
        if (slider1Returning && slider1 != null)
        {
            slider1.value = Mathf.MoveTowards(slider1.value, 0.5f, returnSpeed * Time.deltaTime);
            if (Mathf.Abs(slider1.value - 0.5f) < 0.001f) slider1Returning = false;
        }

        if (slider2Returning && slider2 != null)
        {
            slider2.value = Mathf.MoveTowards(slider2.value, 0.5f, returnSpeed * Time.deltaTime);
            if (Mathf.Abs(slider2.value - 0.5f) < 0.001f) slider2Returning = false;
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Debug.Log("OnPointerUp");
        // Проверим, какой слайдер отпускали
        if (eventData.pointerPress != null)
        {
            if (eventData.pointerPress.GetComponent<Slider>() == slider1)
            {
                if (Mathf.Abs(slider1.value - 0.5f) <= deadZone) slider1Returning = true;
            }
            else if (eventData.pointerPress.GetComponent<Slider>() == slider2)
            {
                if (Mathf.Abs(slider2.value - 0.5f) <= deadZone) slider2Returning = true;
            }
        }
    }


}