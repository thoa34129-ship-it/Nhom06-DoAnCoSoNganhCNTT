using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HuongDanChoi : MonoBehaviour
{
    void Start()
    {
      
        Time.timeScale = 0;
    }

    void Update()
    {
     
        if (Input.GetKeyDown(KeyCode.X))
        {
            TatHuongDan();
        }
    }


    public void TatHuongDan()
    {
        Time.timeScale = 1; 
        gameObject.SetActive(false); 
    }
}