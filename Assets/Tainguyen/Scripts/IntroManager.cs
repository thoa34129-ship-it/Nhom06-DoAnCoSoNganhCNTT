using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class IntroManager : MonoBehaviour
{
    [Header("Cài đặt Hình Ảnh")]
    [Tooltip("Kéo 4 tấm ảnh UI Image vào đây")]
    public Image[] danhSachAnh;

    [Tooltip("Kéo chữ GAME LOADED vào đây (nếu có)")]
    public GameObject chuGameLoaded;

    [Header("Cài đặt Thời Gian")]
    [Tooltip("Thời gian mỗi ảnh mờ lên (giây)")]
    public float thoiGianFade = 1.0f;

    [Tooltip("Thời gian chờ giữa các bức ảnh (giây)")]
    public float thoiGianChoGiuaCacAnh = 1.0f;

    [Tooltip("Thời gian nán lại xem toàn bộ ảnh trước khi qua Map (giây)")]
    public float thoiGianChoCuoiCung = 2.0f;

    [Header("Chuyển Cảnh")]
    public string tenSceneChuyenTiep = "MapSelect";

    void Start()
    {
      
        if (chuGameLoaded != null)
        {
            chuGameLoaded.SetActive(false);
        }

        foreach (Image anh in danhSachAnh)
        {
            Color mauSac = anh.color;
            mauSac.a = 0f; 
            anh.color = mauSac;
        }

      
        StartCoroutine(ChayIntroTuDong());
    }

    IEnumerator ChayIntroTuDong()
    {
       
        for (int i = 0; i < danhSachAnh.Length; i++)
        {
           
            yield return StartCoroutine(HienAnhTuTu(danhSachAnh[i]));

        
            yield return new WaitForSeconds(thoiGianChoGiuaCacAnh);
        }

        
        if (chuGameLoaded != null)
        {
            chuGameLoaded.SetActive(true);
        }

        yield return new WaitForSeconds(thoiGianChoCuoiCung);
        SceneManager.LoadScene(tenSceneChuyenTiep);
    }

    IEnumerator HienAnhTuTu(Image anhCanHien)
    {
        Color mauSac = anhCanHien.color;
        float thoiGianDaChay = 0f;

        while (thoiGianDaChay < thoiGianFade)
        {
            thoiGianDaChay += Time.deltaTime;
            mauSac.a = Mathf.Clamp01(thoiGianDaChay / thoiGianFade);
            anhCanHien.color = mauSac;
            yield return null;
        }

        mauSac.a = 1f; 
        anhCanHien.color = mauSac;
    }
}