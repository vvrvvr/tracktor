using UnityEngine;

namespace ChobiAssets.KTP
{
    public class Bulldozer_Control_Input_CS : Wheel_Control_Input_00_Base_CS
    {
        Vector2 currentAxis;
        Vector2 targetAxis;
        float turnVelocity;

        public override void Get_Input()
        {
            if (!wheelControlScript.isSelected)
            {
                wheelControlScript.moveAxis = Vector2.zero;
                return;
            }

            // Получаем ввод для левой гусеницы (W/S)
            float leftTrackInput = 0f;
            if (Input.GetKey(KeyCode.O)) leftTrackInput = 1f;
            if (Input.GetKey(KeyCode.S)) leftTrackInput = -1f;

            // Получаем ввод для правой гусеницы (O/L)
            float rightTrackInput = 0f;
            if (Input.GetKey(KeyCode.W)) rightTrackInput = 1f;
            if (Input.GetKey(KeyCode.L)) rightTrackInput = -1f;
            
            if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.S))
            {
               rightTrackInput = 0f;
               leftTrackInput = 0f;
               
            }
            
            // Если одновременно зажаты O + S → левую гусеницу обнуляем
            if (Input.GetKey(KeyCode.O) && Input.GetKey(KeyCode.L))
            {
                rightTrackInput = 0f;
                leftTrackInput = 0f;
            }
            
            if (Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.L))
            {
                rightTrackInput = 1f;
                leftTrackInput = -1f;
               
            }
            
            if (Input.GetKey(KeyCode.O) && Input.GetKey(KeyCode.S))
            {
                leftTrackInput = 1f;
                rightTrackInput = -1f;
               
            }
            

            // Преобразуем в стандартный формат оси (x - поворот, y - движение вперед/назад)
            // Для раздельного управления: 
            // y = среднее значение обеих гусениц (общее движение вперед/назад)
            // x = разница между гусеницами (поворот)
            
            targetAxis.y = (leftTrackInput + rightTrackInput) / 2f; // Общее движение
            targetAxis.x = (rightTrackInput - leftTrackInput) / 2f; // Разница для поворота

            // Плавное изменение значений (исправлены параметры)
            currentAxis.x = Mathf.SmoothDamp(currentAxis.x, targetAxis.x, ref turnVelocity, 0.1f);
            currentAxis.y = Mathf.MoveTowards(currentAxis.y, targetAxis.y, 2.0f * Time.deltaTime);

            // Устанавливаем значения осей
            wheelControlScript.moveAxis = currentAxis;
        }
    }
}