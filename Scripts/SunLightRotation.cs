using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SunLightRotation : MonoBehaviour
{
    public Light directionalLight; 
    public float rotationSpeed = 10f;
    public bool GetSunDirectionSystemTime;
    private float timeOfDay = 0f; 

    void Update()
    {

        if(Input.GetKeyDown(KeyCode.V))
        {
            if(GetSunDirectionSystemTime)
            {
                GetSunDirectionSystemTime = false;
            }
            else
            {
                GetSunDirectionSystemTime = true;
            }
        }

        if(GetSunDirectionSystemTime)
        {
            // تبدیل ساعت جاری به درصدی از روز (۰ تا ۱)
            float timePercent = (System.DateTime.Now.Hour + System.DateTime.Now.Minute / 60f + System.DateTime.Now.Second / 3600f) / 24f;

            // زاویه نور بر اساس زمان (در ۰ = نیمه شب، ۰.۵ = ظهر)
            float sunAngle = timePercent * 360f - 90f; // -90 تا خورشید از افق شروع کنه

            directionalLight.transform.rotation = Quaternion.Euler(sunAngle, 170f, 0f);
        }
        else
        {
            timeOfDay += Time.deltaTime / 24f;  // 24 ساعت در روز
        
            if (timeOfDay > 1f)
            {
                timeOfDay = 0f;
            }

            // تبدیل زمان روز به زاویه چرخش (0 تا 360 درجه)
            float angle = timeOfDay * 360f;

            directionalLight.transform.rotation = Quaternion.Euler(angle - 90f, 170f, 0f);
        }
    }
}
