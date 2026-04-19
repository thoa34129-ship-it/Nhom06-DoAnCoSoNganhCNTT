using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class LevelSelect : MonoBehaviour
{
    [Header("1. Danh sách các nút Map")]
    public Button[] danhSachNut;
    public GameObject[] danhSachOKhoa;

    [Header("2. Giao diện Loading (Thanh trượt & Chữ)")]
    public GameObject manHinhLoading;
    public Slider thanhLoading;
    public TextMeshProUGUI chuPhanTram;

    [Tooltip("Thời gian màn hình loading hiển thị (tính bằng giây)")]
    public float thoiGianLoading = 3f;

    [Header("3. Hoạt ảnh Loading (6 tấm hình)")]
    public Image iconLoadingDong;
    public Sprite[] danhSachAnhLoading;
    public float tocDoChayHinh = 10f;

    void Start()
    {
        if (manHinhLoading != null) manHinhLoading.SetActive(false);

#if UNITY_EDITOR
        
        //PlayerPrefs.DeleteAll(); 
#endif

        CapNhatTrangThaiMap();
    }

    void CapNhatTrangThaiMap()
    {
        for (int i = 0; i < danhSachNut.Length; i++)
        {
            string tenKhoaCanTim = "Map" + (i + 1) + "_Unlocked";
            bool daMoKhoa = (i == 0) || (PlayerPrefs.GetInt(tenKhoaCanTim, 0) == 1);

            if (daMoKhoa)
            {
                danhSachNut[i].interactable = true;
                if (i < danhSachOKhoa.Length && danhSachOKhoa[i] != null) danhSachOKhoa[i].SetActive(false);
            }
            else
            {
                danhSachNut[i].interactable = false;
                if (i < danhSachOKhoa.Length && danhSachOKhoa[i] != null) danhSachOKhoa[i].SetActive(true);
            }
        }
    }

    public void ChonMap(int soMap)
    {
        string tenMap = "Map" + soMap;
        StartCoroutine(QuaTrinhNapMap(tenMap));
    }

    public void VeMenu()
    {
        StartCoroutine(QuaTrinhNapMap("MenuChinh"));
    }

    IEnumerator QuaTrinhNapMap(string tenMapCanNap)
    {
  
        if (manHinhLoading != null) manHinhLoading.SetActive(true);

       
        GameObject pauseSystem = GameObject.Find("NutPause");
        if (pauseSystem != null)
        {
            pauseSystem.SetActive(false);
        }

        AsyncOperation tienTrinh = SceneManager.LoadSceneAsync(tenMapCanNap);
        tienTrinh.allowSceneActivation = false;

        float tienDoAo = 0f;
        float dongHoDemHinh = 0f;
        int khungHinhHienTai = 0;
        float tocDoChayUI = 1f / thoiGianLoading;

        while (!tienTrinh.isDone)
        {
            float tienDoThat = Mathf.Clamp01(tienTrinh.progress / 0.9f);
            tienDoAo = Mathf.MoveTowards(tienDoAo, tienDoThat, Time.deltaTime * tocDoChayUI);

            if (thanhLoading != null) thanhLoading.value = tienDoAo;
            if (chuPhanTram != null) chuPhanTram.text = Mathf.RoundToInt(tienDoAo * 100f) + "%";

            if (iconLoadingDong != null && danhSachAnhLoading != null && danhSachAnhLoading.Length > 0)
            {
                dongHoDemHinh += Time.deltaTime;

                if (dongHoDemHinh >= (1f / tocDoChayHinh))
                {
                    dongHoDemHinh = 0f;
                    khungHinhHienTai++;

                    if (khungHinhHienTai >= danhSachAnhLoading.Length)
                    {
                        khungHinhHienTai = 0;
                    }
                    iconLoadingDong.sprite = danhSachAnhLoading[khungHinhHienTai];
                }
            }

            if (tienDoAo >= 1f)
            {
                tienTrinh.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}