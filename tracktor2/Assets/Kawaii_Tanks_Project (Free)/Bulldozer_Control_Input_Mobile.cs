using UnityEngine;

namespace ChobiAssets.KTP
{
    public class Bulldozer_Control_Input_Mobile : Wheel_Control_Input_00_Base_CS
    {
        Vector2 currentAxis;
        Vector2 targetAxis;
        float turnVelocity;
        public TrackInputManager trackInputManager;

        public override void Get_Input()
        {
            if (!wheelControlScript.isSelected)
            {
                wheelControlScript.moveAxis = Vector2.zero;
                return;
            }

            // Получаем ввод для левой гусеницы (W/S)
            float leftTrackInput = 0f;
            leftTrackInput = trackInputManager.slider2Positive + trackInputManager.slider1Negative; //if (Input.GetKey(KeyCode.O))
            

            // Получаем ввод для правой гусеницы (O/L)
            float rightTrackInput = 0f;
             rightTrackInput = trackInputManager.slider1Positive + trackInputManager.slider2Negative;//if (Input.GetKey(KeyCode.W))
            // rightTrackInput = -1f; //if (Input.GetKey(KeyCode.L))
            
            
            if (trackInputManager.slider1Positive > 0f && trackInputManager.slider2Negative < 0f ) // W+L
            {
               rightTrackInput = trackInputManager.slider1Positive ;
               leftTrackInput = trackInputManager.slider2Negative;
                
               
            }
            
            if (trackInputManager.slider1Negative < 0f && trackInputManager.slider2Positive > 0f) //O+S
            {
                rightTrackInput  = trackInputManager.slider1Negative;
                leftTrackInput = trackInputManager.slider2Positive;
               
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