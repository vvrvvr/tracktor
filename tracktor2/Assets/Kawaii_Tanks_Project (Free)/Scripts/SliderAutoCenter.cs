using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Slider))]
public class SliderAutoCenter : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IEndDragHandler
{
    [Header("Настройки")]
    [Range(0f, 0.5f)]
    public float deadZone = 0.05f; // допустимое отклонение от 0.5 для автозахвата
    public float returnSpeed = 2f; // скорость возврата к 0.5 (единиц в секунду)
    public bool startCentered = true;

    Slider slider;
    bool returning = false;
    bool dragging = false;

    void Awake()
    {
        slider = GetComponent<Slider>();
    }

    void Start()
    {
        if (startCentered)
            slider.value = 0.5f;
    }

    void Update()
    {
        if (returning && !dragging)
        {
            slider.value = Mathf.MoveTowards(slider.value, 0.5f, returnSpeed * Time.deltaTime);
            if (Mathf.Abs(slider.value - 0.5f) <= 0.0005f)
                returning = false;
        }
    }

// Пользователь начал тач/клик — отменяем возврат
    public void OnPointerDown(PointerEventData eventData)
    {
        dragging = true;
        returning = false;
    }

// Пользователь отпустил — пробуем запустить возврат (если в deadZone)
    public void OnPointerUp(PointerEventData eventData)
    {
        dragging = false;
        TryStartReturn();
    }

// Иногда удобнее ловить EndDrag (особенно при перетаскивании handle)
    public void OnEndDrag(PointerEventData eventData)
    {
        dragging = false;
        TryStartReturn();
    }

    void TryStartReturn()
    {
        if (Mathf.Abs(slider.value - 0.5f) <= deadZone)
            returning = true;
    }

// Вызов извне (если нужно принудительно вернуть)
    public void ForceReturn()
    {
        returning = true;
        dragging = false;
    }


}