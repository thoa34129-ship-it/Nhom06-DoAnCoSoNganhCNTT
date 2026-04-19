using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
  
            if (GameManager.instance.soDoHienTai == 0)
            {
            
                GameManager.instance.HienBangThua("Tay không mà đòi chuồn à? Quay lại ăn trộm!");
            }
            else
            {
              
                GameManager.instance.KetThucManChoi();
            }
        }
    }
}