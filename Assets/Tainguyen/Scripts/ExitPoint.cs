using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExitPoint : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // Đã đổi thành soDoHienTai
            if (GameManager.instance.soDoHienTai == 0)
            {
                // Nếu chưa nhặt gì -> Ép thua cuộc
                GameManager.instance.HienBangThua("Tay không mà đòi chuồn à? Quay lại ăn trộm!");
            }
            else
            {
                // Nếu đã có đồ trong người -> Cho phép qua cửa / Chiến thắng
                GameManager.instance.KetThucManChoi();
            }
        }
    }
}