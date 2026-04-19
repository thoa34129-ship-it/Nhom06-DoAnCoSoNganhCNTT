using UnityEngine;
using UnityEngine.UI;

public class CaiDatAmThanh : MonoBehaviour
{
    [Header("Kéo 2 thanh trượt từ Hierarchy vào đây")]
    public Slider thanhNhac;
    public Slider thanhAmThanhTong;

    void Start()
    {
        if (QuanLyNhac.instance != null && QuanLyNhac.instance.loaNhacNen != null)
        {
            thanhNhac.value = QuanLyNhac.instance.loaNhacNen.volume;
        }

        thanhAmThanhTong.value = AudioListener.volume;
    }

   
    public void ChinhNhacNen(float giaTri)
    {
        if (QuanLyNhac.instance != null && QuanLyNhac.instance.loaNhacNen != null)
        {
            QuanLyNhac.instance.loaNhacNen.volume = giaTri;
        }
    }

 
    public void ChinhAmThanhTong(float giaTri)
    {
        AudioListener.volume = giaTri; 
    }
}