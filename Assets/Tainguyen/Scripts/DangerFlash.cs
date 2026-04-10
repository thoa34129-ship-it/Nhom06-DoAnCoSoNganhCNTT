using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; 

public class DangerFlash : MonoBehaviour
{
    public Image redPanel;          
    public float flashSpeed = 5f;   
    public float maxAlpha = 0.5f;   

    private bool isFlashing = false;

    void Update()
    {
        if (isFlashing)
        {

            float alpha = Mathf.PingPong(Time.time * flashSpeed, maxAlpha);

      
            var tempColor = redPanel.color;
            tempColor.a = alpha;
            redPanel.color = tempColor;
        }
        else
        {
          
            if (redPanel.color.a > 0)
            {
                var tempColor = redPanel.color;
                tempColor.a = 0;
                redPanel.color = tempColor;
            }
        }
    }

  
    public void StartFlashing()
    {
        isFlashing = true;
    }


    public void StopFlashing()
    {
        isFlashing = false;
    }
}